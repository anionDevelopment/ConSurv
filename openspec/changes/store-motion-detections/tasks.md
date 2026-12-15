## 1. Backend

- [x] 1.1 Add `Migration000010` (PostgreSQL and MariaDB) with the column `MotionDetectionIsEnabled` and the table `MotionDetections`.
- [x] 1.2 Store and read the setting and the detected motions (persistence, business-logic).
- [x] 1.3 Detect motion only for the cameras for which it is enabled and store every detected motion (`MotionDetectionService`).
- [x] 1.4 Add the actions `GetMotionDetectionIsEnabled`, `SetMotionDetectionIsEnabled` and `GetMotionDetections` to the `CameraController`.
- [x] 1.5 Add tests (persistence, controller, permissions of access-tokens).

## 2. Documentation and verification

- [x] 2.1 Update the changelog and the feature-table.
- [x] 2.2 Run the build-pipeline of the repository (regenerates the api-client and the database-diagrams).
