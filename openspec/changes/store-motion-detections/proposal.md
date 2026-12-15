## Why

A detected motion is only written to the audit-log and counted in the metrics. Afterwards nobody can ask when which
camera detected motion, and the motion-detection can not be switched off for a single camera.

## What Changes

- A camera has the setting `MotionDetectionIsEnabled` (new column of the table `Cameras`), which is retrievable and
  changeable by the api of the `CameraController`. Existing and new cameras detect motion, as before.
- Every detected motion of a camera is stored in the new table `MotionDetections` (`Migration000010`).
- `CameraController/GetMotionDetections/{cameraId}` returns the moments at which motion was detected for one camera,
  optionally restricted by the query-parameters `from` and `until`.
- The moments are not sensitive data: an access-token without the permission to retrieve sensitive data can retrieve
  them.

## Capabilities

### New Capabilities

- `motion-detections`: switching the motion-detection per camera, storing and retrieving the detected motions.

## Impact

- Backend: `Camera`, persistence, `BusinessLogicService`, `MotionDetectionService`, `CameraController`.
- Database: `Migration000010` for PostgreSQL and MariaDB.
- Frontend: only the generated api-client changes.
