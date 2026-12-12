# business-logic-access-tokens Specification

## Purpose

Defines the access-tokens which a user generates for themselves, so that a client (for example the app ConSurvViewer)
can use ConSurv on behalf of the user without the username and the password of the user. These access-tokens are not
the access-tokens of a login (the table `AccessToken`), which belong to a session.

## Requirements

### Requirement: A user generates access-tokens on the settings-page

A user SHALL be able to generate an access-token on the settings-page of the web-ui. A token SHALL have an id, an
optional name and an optional expiration-moment. Its value SHALL be generated with
`GRYLibrary.Core.Misc.Utilities.GenerateSecureRandomValue` with the prefix `consurv`, so that it has the form
`consurv_<64 random hex-characters>`.

#### Scenario: A token is generated

- **WHEN** a user generates a token
- **THEN** its value is shown once on the settings-page and is not retrievable afterwards
- **AND** its id is shown together with its value, so that the user can assign the value to the token in the list of
  tokens

#### Scenario: A token is generated with an expiration-moment in the past

- **WHEN** a user generates a token with an expiration-moment which is not in the future
- **THEN** it is refused

### Requirement: Only the hash of the value of a token is stored

The database SHALL store only the hex-encoded sha256-hash of the value of a token (table `UserAccessTokens`), never
the value itself.

#### Scenario: The database is read

- **WHEN** somebody reads the table `UserAccessTokens`
- **THEN** no value of a token can be taken from it

### Requirement: A user sees and deletes the own tokens

The settings-page SHALL show a table of the tokens of the user with their name, their id and their
expiration-moment and SHALL offer to delete each of them. It SHALL never show the value of an existing token.

#### Scenario: A token of another user is to be deleted

- **WHEN** a user tries to delete a token which belongs to another user
- **THEN** it is refused as if the token did not exist, and the token stays usable

#### Scenario: A token is deleted

- **WHEN** a user deletes a token
- **THEN** every request with its value is rejected from then on

### Requirement: A token replaces the login

A request which contains the value of a usable token in the header `X-AccessToken` SHALL be authenticated as the user
of the token and SHALL be authorized with the roles of that user. This applies to the actions of every controller except
the `UserController`. The check is done by `ConSurvAuthenticationMiddleware` and `ConSurvAuthorizationMiddleware`, which
extend the middlewares of GRYLibrary.

#### Scenario: A client uses a token

- **WHEN** a client sends only the value of a token, without a username
- **THEN** it can do everything the user of the token can do outside of the `UserController`

### Requirement: A token is not usable for the user-controller

The `UserController` SHALL NOT be accessible with the value of a token, so that a token can not log in, change the
account of the user (for example the password) or generate, list or delete tokens. For this, the `UserController` is
marked with `NotAccessibleWithUserAccessTokenAttribute`.

#### Scenario: A token is used for the user-controller

- **WHEN** a request to an action of the `UserController` contains the value of a token instead of the access-token of
  a login
- **THEN** the request is treated as not authenticated

### Requirement: An expired token is rejected but kept

A token whose expiration-moment is reached SHALL be rejected. It SHALL stay in the table of the settings-page until the
user deletes it.

#### Scenario: An expired token is used

- **WHEN** a request contains the value of an expired token
- **THEN** the request is treated as not authenticated
