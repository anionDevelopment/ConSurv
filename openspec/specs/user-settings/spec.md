# user-settings Specification

## Purpose

Defines which settings a user can choose for themselves, how they are stored and how they take effect in the
user-interface.

## Requirements

### Requirement: Every setting of a user has a table of its own

Every setting of a user SHALL be stored in a table of its own whose name begins with `UserSettings`
(`UserSettingsTheme`, `UserSettingsTimeFormat`). A user SHALL have at most one entry per table, and a table whose
setting has a fixed set of values SHALL only accept these values.

#### Scenario: A value which is not part of the set is stored

- **WHEN** a color-scheme other than `system`, `light` and `dark`, or a time-format other than `Iso8601`, `American`
  and `European` is to be stored
- **THEN** it is refused and the stored value stays unchanged

#### Scenario: A user did not choose a value

- **WHEN** a user has no entry for a setting
- **THEN** the color-scheme is `system` and the time-format is `Iso8601`

### Requirement: A user chooses the color-scheme

A user SHALL be able to choose the color-scheme (`system`, `light` or `dark`) on the settings-page. The choice SHALL
be stored for the user, so that it applies again after a new login and on another device.

#### Scenario: The color-scheme is changed

- **WHEN** a user changes the color-scheme on the settings-page
- **THEN** the user-interface follows it immediately and the stored value of the user is updated

### Requirement: A user chooses the format of timestamps

A user SHALL be able to choose on the settings-page in which format timestamps are shown. Every format SHALL show
the offset of the time-zone, and a timestamp SHALL be shown in the time-zone of the device.

| Format    | Example                      |
| --------- | ---------------------------- |
| Iso8601   | `2026-12-07 14:05:09 +01:00` |
| American  | `12/07/2026 02:05 PM +01:00` |
| European  | `07.12.2026 14:05 +01:00`    |

#### Scenario: A timestamp is shown

- **WHEN** a part of the web-ui shows a point in time
- **THEN** it uses the timestamp-component, which gets the format of the user passed in and shows the timestamp in it

#### Scenario: No format is known

- **WHEN** the timestamp-component gets no format, because the user did not choose one or nobody is logged in
- **THEN** the timestamp is shown as `Iso8601`
