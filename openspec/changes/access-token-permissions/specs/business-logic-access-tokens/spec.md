## ADDED Requirements

### Requirement: A token is restricted by its permissions

A token SHALL have the permissions `IsAllowedToModify` and `IsAllowedToRetrieveSensitiveData`, which are stored per
token in the table `UserAccessTokens`. A request which is authenticated with a token SHALL only be permitted if the
token has every permission the called action requires. The access-token of a login SHALL NOT be restricted by this.

#### Scenario: A token without any permission reads data which is not sensitive

- **WHEN** a request to the list of the cameras contains a token without any permission
- **THEN** the request is answered like a request of the user of the token

#### Scenario: A token existed before the permissions were introduced

- **WHEN** the database is migrated
- **THEN** every existing token has both permissions

### Requirement: An action modifies data unless it is marked as read-only

An action SHALL be treated as modifying data unless it is marked with `ReadOnlyOperation` (an attribute of GRYLibrary).
An action which modifies data SHALL require the permission `IsAllowedToModify`.

#### Scenario: A token without the permission to modify calls a modifying action

- **WHEN** a request to an action which is not marked with `ReadOnlyOperation` (for example `CreateCamera`) contains a
  token with `IsAllowedToModify` = `false`
- **THEN** the request is answered with 403 and nothing is changed

### Requirement: An action returns sensitive data only if it is marked so

An action SHALL be treated as returning sensitive data only if it is marked with `RetrievesSensitiveData` (an attribute
of GRYLibrary). Such an action SHALL require the permission `IsAllowedToRetrieveSensitiveData`. No
action of the api is marked currently, because none of them returns data which is considered as sensitive: neither the
preview-pictures, the live-stream and the recorded videos nor the list of the running processes.

#### Scenario: A token without the permission to retrieve sensitive data requests sensitive data

- **WHEN** a request to an action which is marked with `RetrievesSensitiveData` contains a token with
  `IsAllowedToRetrieveSensitiveData` = `false`
- **THEN** the request is answered with 403

### Requirement: The permissions are chosen once

The settings-page SHALL offer one checkbox per permission when a token is generated, both not checked initially, and
SHALL show the permissions of every token in the table of the tokens. The permissions of a token SHALL NOT be
changeable after the token was generated.

#### Scenario: A token is generated without checking a checkbox

- **WHEN** a user generates a token and checks no checkbox
- **THEN** the token has neither permission

#### Scenario: The permissions of a token are to be changed

- **WHEN** a user wants other permissions for a client
- **THEN** the user has to generate a new token, because neither the web-ui nor the api offer to change them

## MODIFIED Requirements

### Requirement: A token replaces the login

A request which contains the value of a usable token in the header `X-AccessToken` SHALL be authenticated as the user
of the token and SHALL be authorized with the roles of that user, within the permissions of the token. This applies to
the actions of every controller except the `UserController`. The check is done by `ConSurvAuthenticationMiddleware` and
`ConSurvAuthorizationMiddleware`, which extend the middlewares of GRYLibrary.

#### Scenario: A client uses a token

- **WHEN** a client sends only the value of a token, without a username
- **THEN** it can do what the user of the token can do outside of the `UserController`, as far as the permissions of the
  token allow it
