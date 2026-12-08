# web-ui-tables Specification

## Purpose

Defines that every table of the user-interface shows lines which separate its cells from each other.

## Requirements

### Requirement: A table shows lines which separate its cells

Every table of the web-ui SHALL show lines which separate its cells from each other, so that it stays readable which value belongs to which row and column. The color of the lines SHALL be taken from the color-palette through the theme.

#### Scenario: An existing table is shown

- **WHEN** a page of the web-ui shows a table
- **THEN** every cell of the table, a header-cell as well as a data-cell, is separated from its neighbor-cells by a line

#### Scenario: A new table is added

- **WHEN** a table is added to the web-ui
- **THEN** it shows the lines which separate its cells without defining them on its own, because the rule is defined once for all tables
