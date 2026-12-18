## Why

An access-token which a user generates can do everything the user can do outside of the `UserController`.
A client which only has to read (for example a dashboard) therefore holds a token which could also remove cameras, and a
leaked token exposes everything.
A token has to be restrictable to what its client needs.

## What Changes

- A token gets two permissions, both switches: `IsAllowedToModify` and `IsAllowedToRetrieveSensitiveData`. Further
  switches are expected later.
- The permissions are stored per token in two new columns of the table `UserAccessTokens` (`Migration000009`). Tokens
  which exist already keep both permissions.
- Every action declares by attributes of GRYLibrary whether it only reads (`ReadOnlyOperation`) and whether it returns
  sensitive data (`RetrievesSensitiveData`). `ConSurvAuthorizationMiddleware` refuses a request whose token does not
  have the permissions which the action requires with 403.
- The settings-page offers one checkbox per permission when a token is generated and shows the permissions in the
  table of the tokens. They can not be changed afterwards.
- **BREAKING**: `GenerateAccessToken` has the two new properties; a token which is generated without them has neither
  permission.

## Capabilities

### Modified Capabilities

- `business-logic-access-tokens`: a token is restricted by its permissions.

## Impact

- Backend: `UserAccessToken`, `GenerateUserAccessTokenDTO`, `UserAccessTokenDTO`, persistence, `BusinessLogicService`,
  both middlewares, attributes at the actions of all controllers which accept tokens.
- Database: `Migration000009` for PostgreSQL and MariaDB.
- Frontend: `access-tokens`-component, generated api-client, visual-regression-baselines of the settings-page.
- Requires GRYLibrary v2.1.18.
