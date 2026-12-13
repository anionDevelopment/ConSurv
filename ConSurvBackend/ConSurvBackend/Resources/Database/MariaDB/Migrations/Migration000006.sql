-- Every setting of a user gets a table of its own, so that the database itself can guarantee which values are valid. The names of these tables begin with "UserSettings".
-- The former generic key-value-store `UserSettings` only ever held the key "Theme", so the table `UserSettingsTheme` for exactly that setting replaces it.
-- A row with another key or with a value which is not a color-scheme was never read as anything else than the default "system", so not taking it over changes nothing for the user.
-- The table is created and filled instead of renaming and altering `UserSettings`: MariaDB can not rebuild a table which was renamed before when its data-directory is located on a case-insensitive file-system (lower_case_table_names=2).
CREATE TABLE `UserSettingsTheme` (
    `UserId` varchar(255) not null,
    `Theme` varchar(255) not null COLLATE utf8mb4_unicode_ci,
    CONSTRAINT `PK_UserSettingsTheme` PRIMARY KEY (`UserId`),
    CONSTRAINT `CK_UserSettingsTheme_Theme` CHECK (`Theme` IN ('system', 'light', 'dark'))
) CHARACTER SET=utf8mb4;
INSERT INTO `UserSettingsTheme`(`UserId`, `Theme`) SELECT `UserId`, `Value` FROM `UserSettings` WHERE `Key`='Theme' AND `Value` IN ('system', 'light', 'dark');
DROP TABLE `UserSettings`;

-- The format in which a user wants timestamps to be shown. The entry is optional; a user without one gets "Iso8601".
CREATE TABLE `UserSettingsTimeFormat` (
    `UserId` varchar(255) not null,
    `TimeFormat` varchar(255) not null,
    CONSTRAINT `PK_UserSettingsTimeFormat` PRIMARY KEY (`UserId`),
    CONSTRAINT `FK_UserSettingsTimeFormat_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`),
    CONSTRAINT `CK_UserSettingsTimeFormat_TimeFormat` CHECK (`TimeFormat` IN ('Iso8601', 'American', 'European'))
) CHARACTER SET=utf8mb4;

-- The installation-wide settings as key-value-store. A setting without an entry has its default-value.
CREATE TABLE `Settings` (
    `Key` varchar(255) not null,
    `Value` longtext not null COLLATE utf8mb4_unicode_ci,
    CONSTRAINT `PK_Settings` PRIMARY KEY (`Key`)
) CHARACTER SET=utf8mb4;

-- The profile-picture of a user as it was retrieved from the profile-picture-provider (Gravatar) by the backend. Clients only ever get it from here.
-- A row without a picture states that the provider had no picture for the user when it was asked at `LastRetrievalMoment`, so that it is not asked again on every request.
-- The picture is stored base64-encoded, which is the form in which it is delivered to the clients.
CREATE TABLE `UserProfilePictures` (
    `UserId` varchar(255) not null,
    `PictureAsBase64` longtext null,
    `MimeType` varchar(255) null,
    `LastRetrievalMoment` datetime(6) not null,
    CONSTRAINT `PK_UserProfilePictures` PRIMARY KEY (`UserId`),
    CONSTRAINT `FK_UserProfilePictures_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`)
) CHARACTER SET=utf8mb4;
