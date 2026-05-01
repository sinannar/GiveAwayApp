## ADDED Requirements

### Requirement: Admin route requires password entry
The system SHALL require password entry before showing admin functionality at `/admin`.

#### Scenario: Correct admin password
- **WHEN** a user enters the configured admin password on `/admin`
- **THEN** the system reveals the admin interface for that browser session

#### Scenario: Incorrect admin password
- **WHEN** a user enters an incorrect admin password on `/admin`
- **THEN** the system keeps the admin interface hidden and shows an authentication error

### Requirement: Admin password is configurable
The system SHALL read the admin password from configuration, with a default of `4dm!n` when no override is provided.

#### Scenario: Environment override provided
- **WHEN** an admin password is provided through appsettings or environment configuration
- **THEN** the system uses that configured password instead of the default value
