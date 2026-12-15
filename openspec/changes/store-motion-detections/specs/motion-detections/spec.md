## ADDED Requirements

### Requirement: The motion-detection is switched per camera

A camera SHALL have the setting `MotionDetectionIsEnabled`. Motion SHALL only be detected for the cameras for which it
is enabled. The setting SHALL be retrievable with `CameraController/GetMotionDetectionIsEnabled/{cameraId}` by every
user and changeable with `CameraController/SetMotionDetectionIsEnabled/{cameraId}` by moderators.

#### Scenario: The motion-detection of a camera is disabled

- **WHEN** a moderator disables the motion-detection of a camera
- **THEN** no motion is detected and stored for this camera anymore, while the other cameras are not affected

#### Scenario: The setting of an unknown camera is requested

- **WHEN** the setting is retrieved or changed for a camera-id which does not exist
- **THEN** the request is answered with 404

### Requirement: The motion-detection is enabled unless it is disabled explicitly

The setting `MotionDetectionIsEnabled` SHALL be enabled for the cameras which existed before the setting was introduced
and for new cameras. Updating the other properties of a camera SHALL NOT change it.

#### Scenario: The other properties of a camera are updated

- **WHEN** a moderator updates a camera whose motion-detection is disabled
- **THEN** the motion-detection of this camera stays disabled

### Requirement: Every detected motion is stored

Whenever motion is detected for a camera, the moment of the detection SHALL be stored together with the id of the camera
in the table `MotionDetections`. The end of a motion SHALL NOT be stored. The moments of a camera SHALL be removed
together with the camera. A failure of storing SHALL be logged and SHALL NOT stop the motion-detection.

#### Scenario: Motion is detected

- **WHEN** the motion-detector reports the beginning of a motion for a camera
- **THEN** one entry with the camera-id and the moment is stored

### Requirement: The detected motions of a camera are retrievable

`CameraController/GetMotionDetections/{cameraId}` SHALL return the moments at which motion was detected for exactly the
camera of the url, in ascending order. The optional query-parameters `from` and `until` SHALL restrict the result to the
moments within the time-frame (both bounds inclusive); a bound which is not given SHALL NOT restrict the result.

#### Scenario: No time-frame is given

- **WHEN** the moments of a camera are retrieved without `from` and `until`
- **THEN** all moments of this camera are returned and no moment of another camera

#### Scenario: A time-frame is given

- **WHEN** the moments are retrieved with `from` and `until`
- **THEN** only the moments which are not before `from` and not after `until` are returned

#### Scenario: The time-frame ends before it begins

- **WHEN** `until` is before `from`
- **THEN** the request is answered with 400

#### Scenario: The camera does not exist

- **WHEN** the moments are retrieved for a camera-id which does not exist
- **THEN** the request is answered with 404

### Requirement: The detected motions are not sensitive data

The action `GetMotionDetections` SHALL be marked with `ReadOnlyOperation` and SHALL NOT be marked with
`RetrievesSensitiveData`, because the moments are not sensitive data.

#### Scenario: An access-token without permissions is used

- **WHEN** the moments are retrieved with an access-token which is allowed neither to modify nor to retrieve sensitive
  data
- **THEN** the moments are returned
