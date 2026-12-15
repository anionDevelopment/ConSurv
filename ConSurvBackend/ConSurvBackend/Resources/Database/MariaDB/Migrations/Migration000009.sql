-- The permissions of the access-tokens which users generate: every permission is a switch which is stored per token and which can not be changed after the token was generated.
-- "IsAllowedToModify": the token can be used for operations which modify data. "IsAllowedToRetrieveSensitiveData": the token can be used for operations which return sensitive data.
-- The tokens which exist already keep being allowed to do everything, because they were generated without any restriction. A new token always states its permissions, so the columns have no default.
ALTER TABLE `UserAccessTokens` ADD COLUMN `IsAllowedToModify` boolean not null default true;
ALTER TABLE `UserAccessTokens` ADD COLUMN `IsAllowedToRetrieveSensitiveData` boolean not null default true;
ALTER TABLE `UserAccessTokens` ALTER COLUMN `IsAllowedToModify` DROP DEFAULT;
ALTER TABLE `UserAccessTokens` ALTER COLUMN `IsAllowedToRetrieveSensitiveData` DROP DEFAULT;
