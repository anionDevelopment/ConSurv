## Why

A user who watches the live-stream of a camera can not see which recordings of this camera exist, and there is no way to
view or download a recording: the action `DownloadVideo` was never implemented.

## What Changes

- The camera-page shows a sortable table with the recordings of the camera below the live-stream.
- A recording can be viewed in a new tab, where the browser plays the mp4-file itself, and it can be downloaded.
- `CameraController/ListVideosOfCamera/{cameraId}` returns the recordings of one camera. They are read directly from the
  filesystem and not stored in the database.
- `CameraController/DownloadVideo/{cameraId}/{filename}` is implemented and streams the recording.

## Capabilities

### New Capabilities

- `camera-recordings`: listing, viewing and downloading the recordings of a camera.

## Impact

- Backend: `BusinessLogicService`, `CameraController`.
- Frontend: camera-page, generated api-client, visual-regression-baselines of the camera-page.
- Database: no change.
