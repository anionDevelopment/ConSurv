# Concepts for the motion-detection

This article describes possible concepts to implement the motion-detection of ConSurv and compares them.
It is a collection of options and a recommendation, not a description of an implemented feature: the
motion-detection is currently disabled in the code (see the feature `feat-3` in the features-table of
`Other/Reference/Reference.md` in the root of the repository).

## Current state

Concepts 1, 3 and 4 are implemented as subtypes of `IMotionDetector` (namespace `ConSurvBackend.Core.MotionDetection`):

- `FrameDifferencingMotionDetector` (concept 1)
- `MotionVectorMotionDetector` (concept 3)
- `FFmpegFilterMotionDetector` (concept 4)

`MotionDetectionService` starts one detection per available camera on the configured detector and writes
an audit-log-entry and a business-metric when motion starts/ends. The old approach based on a perceptual hash was removed.
The choice of the detector is done only by the config-value `MotionDetector` (see `Hints.md`).
A detected motion does not trigger a recording yet.

## Requirements for a concept

A concept has to be measured against these points:

- **Sensitivity:** it detects small moving objects, also in the distance and at night (noisy infrared-images).
- **Robustness:** it does not report changes of the light (clouds, switching between day- and night-mode,
  headlights), noise of the sensor, compression-artifacts, rain, snow, insects in front of the lens and moving
  vegetation as motion, or it allows to configure them away.
- **Costs:** the load per camera fits to the limits of the server (see [Limits](./Limits.md)), also without a
  graphics-card.
- **Dependencies:** it runs in the container-image on Linux and on Windows without native libraries which are
  hard to deliver. This is the point the first approach failed at.
- **Isolation:** the stream of a camera is untrusted input, so decoding it inside of the backend-process should
  be avoided (see the finding `SEC-23`).
- **Usable result:** it tells when the motion started and ended, where in the image it happened and how strong
  it was, so that recordings can be triggered and events can be shown.

## Concepts

### Concept 1: Comparing consecutive images (frame-differencing)

The backend gets small grayscale-images of the stream at a fixed rate (for example 5 images per second with a
width of 320 pixels) and compares every image with the previous one: the absolute difference per pixel is
computed, pixels above a threshold count as changed, and motion is reported if the share of changed pixels (or
the size of the biggest connected changed area) exceeds a second threshold.

- Advantages: very cheap, simple to understand and to configure, needs no library for image-processing (the
  images can be requested from FFmpeg as raw `gray`-frames through a pipe, and the comparison is a loop over a
  byte-array).
- Disadvantages: sensitive to noise and to changes of the light, slow objects produce small differences, an
  object which stops disappears immediately.
- Improvements which keep it cheap: blurring or downscaling before the comparison (removes noise), comparing
  blocks instead of pixels, requiring motion in several consecutive images before an event starts, and a
  cool-down before an event ends.

### Concept 2: Background-model (background-subtraction)

Instead of the previous image, a model of the background is maintained per camera: for example a running average
per pixel (optionally with the variance), or a mixture of Gaussians (MOG2) or KNN as OpenCV offers them. Every
new image is compared with the model, and the model slowly follows the image.

- Advantages: detects slow objects and objects which stop for a while, adapts to slow changes of the light,
  ignores permanently moving things (vegetation) better than frame-differencing if the variance is modeled.
- Disadvantages: needs memory and warm-up-time per camera, sudden changes of the light (day/night-switch) mark
  the whole image as changed until the model adapted, more parameters.
- A running average with a variance per pixel can be implemented without a library. MOG2/KNN require OpenCV,
  which is the dependency that is currently not loadable on Linux.

### Concept 3: Motion-vectors of the video-codec

H.264 and H.265 already contain motion-vectors per macro-block, which the encoder of the camera computed.
FFmpeg can export them (`-flags2 +export_mvs`, side-data `AV_FRAME_DATA_MOTION_VECTORS`, accessible through
`FFmpeg.AutoGen`, which the backend already references). Motion is reported if enough blocks have vectors above
a certain length.

- Advantages: nearly free, because the analysis of the image was already done by the camera; it provides a
  direction and a position; no further decoding of pixels is required for the detection itself.
- Disadvantages: the quality depends on the encoder of the camera, noise produces random vectors in dark
  scenes, intra-coded frames (keyframes) contain no vectors, and reading the side-data requires decoding inside
  of the backend-process through the native FFmpeg-libraries instead of an isolated FFmpeg-process.

### Concept 4: Filters of FFmpeg in the existing processes

FFmpeg itself can measure changes: the filter `select='gt(scene,0.01)'` together with `metadata=print` or
`showinfo` prints a score per image, and `mestimate`/`mpdecimate` are further candidates. An FFmpeg-process per
camera (or an additional output of an existing one) analyzes a downscaled version of the stream and writes the
scores to its standard-output, which the backend reads.

- Advantages: no new dependency and no decoding in the backend-process (the isolation stays as it is), the
  processes for the cameras are already managed and restarted by the backend, hardware-acceleration of the
  decoding can be reused.
- Disadvantages: the `scene`-score is a measure for the whole image like the perceptual hash, so small objects
  are weak signals; there is no position of the motion; the possibilities to tune it are limited to what the
  filters offer.

### Concept 5: Events of the camera (ONVIF)

Most IP-cameras detect motion themselves and offer the result through ONVIF-events (pull-point-subscription or
base-notification, topic `tns1:RuleEngine/CellMotionDetector/Motion` or `tns1:VideoSource/MotionAlarm`). The
backend subscribes to the events and does not analyze images at all.

- Advantages: no load on the server, the camera analyzes the uncompressed image at the full frame-rate, zones and
  the sensitivity are configured in the camera, many cameras additionally classify persons and vehicles.
- Disadvantages: depends on the camera (not every camera supports it, the topics differ, pure RTSP-sources have
  no events), needs credentials for ONVIF in addition to the RTSP-address, the behavior is not uniform across
  cameras, and the configuration lives outside of ConSurv.

### Concept 6: Object-detection with a neural network

A detector (for example a YOLO-model executed with ONNX Runtime) searches persons, vehicles and animals in
images of the stream. An event is created for a detected object instead of for a changed image.

- Advantages: by far the fewest false alarms, the events have a meaning ("person") which can be filtered and
  searched.
- Disadvantages: the highest costs (without a graphics-card only a low rate of small images per camera is
  realistic), a model and a runtime have to be delivered and updated, the license of the model has to fit, and
  objects which the model does not know are not reported.
- It is usually combined with a cheap concept: the detector only runs while one of the other concepts reports
  motion, which makes its costs acceptable.

## Comparison

| Concept                 | Sensitivity for small objects | Robustness against light and noise | Load on the server | New dependency         | Decoding inside of the backend | Position of the motion | Per-camera sensitivity setting feasible within the implementation scope                              |
| ----------------------- | ----------------------------- | ---------------------------------- | ------------------ | ---------------------- | ------------------------------ | ---------------------- | ---------------------------------------------------------------------------------------------------- |
| 1: Frame-differencing   | mid                           | low to mid                         | low                | none                   | no (raw frames from FFmpeg)    | yes                    | yes: pixel-threshold and share of changed blocks are plain numbers                                   |
| 2: Background-model     | high                          | mid                                | low to mid         | none or OpenCV         | no (raw frames from FFmpeg)    | yes                    | yes: threshold in units of the variance (and the adaptation-rate)                                    |
| 3: Motion-vectors       | mid                           | mid                                | very low           | none                   | yes                            | yes                    | yes: minimal vector-length and minimal amount of blocks                                              |
| 4: Filters of FFmpeg    | low                           | low                                | low                | none                   | no                             | no                     | yes: threshold of the `scene`-score, but a change needs a restart of the FFmpeg-process              |
| 5: Events of the camera | depends on the camera         | depends on the camera              | none               | ONVIF-client           | no                             | depends on the camera  | limited: only if the camera exposes the sensitivity through ONVIF; otherwise it is set in the camera |
| 6: Object-detection     | high                          | high                               | high               | model and ONNX Runtime | no (raw frames from FFmpeg)    | yes                    | yes: minimal confidence of the detector (and optionally the object-classes)                          |

The values are estimations from the properties of the concepts. None of them was measured with ConSurv.

## Parts every concept needs

Independent of how motion is detected, these parts are required and can be built once:

- **An abstraction of the detector:** an interface which gets the camera and delivers motion-scores over time, so
  that concepts can be exchanged and combined per camera.
- **Turning scores into events:** a state-machine per camera with a start-threshold, a minimal duration, an
  end-threshold and a cool-down (hysteresis), so that one movement is one event and not hundreds.
- **Zones and masks:** areas of the image which are ignored (a street, a tree) or which are the only ones
  observed, configurable per camera.
- **Consumers of the events:** the recording which is triggered by motion (including some seconds before the
  event, which requires a buffer of the stream), the list of events in the user-interface, the audit-log and
  notifications.
- **Configuration per camera:** the sensitivity, the zones, the used concept and whether the motion-detection
  is enabled at all, with a migration of the persisted configuration.
- **Tests:** recorded example-videos with known movements (and known disturbances without movement), against
  which the thresholds are verified, so that a change of the detector can be evaluated.

## Recommendation

A staged implementation is recommended:

1. **Start with concept 1, fed by FFmpeg:** an FFmpeg-process per camera delivers small grayscale-frames at a low
   rate through a pipe, and the backend compares them block-wise. This removes the dependency on OpenCV (the
   reason why the motion-detection is disabled), keeps the decoding of the untrusted stream outside of the
   backend-process and already provides a position of the motion. Together with the state-machine for events and
   with zones this is a complete, usable feature.
2. **Upgrade to concept 2 where it is not robust enough:** a running average with a variance per pixel replaces
   the comparison with the previous image without changing the rest.
3. **Offer concept 5 as an alternative per camera:** cameras which detect motion reliably themselves do not
   need any load on the server.
4. **Optionally add concept 6 as a second stage** which only confirms the motion the cheap stage reported, for
   installations which need few false alarms and have the hardware for it.

Concept 3 is attractive because of its costs, but it contradicts the goal to decode untrusted streams outside of
the backend-process. Concept 4 has the same weakness as the first approach (one score for the whole image), so
it is only an option if no position and no zones are required.

The decision between these options is open. When it is made, it should be recorded in the architectural
decisions of the product.
