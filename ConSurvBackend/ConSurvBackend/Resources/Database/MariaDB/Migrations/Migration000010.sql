-- Whether motion is detected for a camera. The motion-detection is switched per camera; the cameras which exist already and new cameras detect motion, as it was the case for every camera before.
ALTER TABLE `Cameras` ADD COLUMN `MotionDetectionIsEnabled` boolean not null default true;

-- The moments at which motion was detected for a camera (the beginning of a motion), so that it can be retrieved afterwards when which camera detected motion.
-- The moments of a camera are removed together with the camera.
CREATE TABLE `MotionDetections` (
    `Id` varchar(255) not null,
    `CameraId` varchar(256) not null,
    `DetectedMoment` datetime(6) not null,
    CONSTRAINT `PK_MotionDetections` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_MotionDetections_CameraId` FOREIGN KEY (`CameraId`) REFERENCES `Cameras`(`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_MotionDetections_CameraId_DetectedMoment` ON `MotionDetections` (`CameraId`, `DetectedMoment`);
