## 1. Backend

- [x] 1.1 Add `Migration000009` (PostgreSQL and MariaDB) with the two columns; existing tokens get both permissions.
- [x] 1.2 Store and read the permissions (`UserAccessToken`, statements, persistence, business-logic, DTOs, controller).
- [x] 1.3 Mark the actions with `ReadOnlyOperation` and `RetrievesSensitiveData`.
- [x] 1.4 Refuse a request which exceeds the permissions of its token with 403 in `ConSurvAuthorizationMiddleware`.
- [x] 1.5 Add tests (persistence, middleware, marking of the actions).

## 2. Frontend

- [x] 2.1 Add the checkboxes and the columns to the `access-tokens`-component and extend its tests.
- [x] 2.2 Regenerate the api-client and the visual-regression-baselines of the settings-page.

## 3. Documentation and verification

- [x] 3.1 Update the changelog and the feature-table.
- [x] 3.2 Update `packages.lock.json` of both projects (requires the released GRYLibrary v2.1.18).
- [x] 3.3 Run the build-pipeline of the repository and the task `Translate`.
