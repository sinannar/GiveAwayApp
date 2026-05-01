## ADDED Requirements

### Requirement: Default route is attendee-first event portal
The system SHALL make the default route (`/`) the attendee login and joined-events experience.

#### Scenario: First visit
- **WHEN** a visitor lands on `/` without attendee session state
- **THEN** the system shows attendee identity capture instead of a generic home page

#### Scenario: Returning attendee in same session
- **WHEN** a visitor lands on `/` with attendee session state restored
- **THEN** the system shows the attendee event portal directly

### Requirement: Public shell does not expose admin navigation
The system SHALL not show admin navigation in the public attendee shell.

#### Scenario: Attendee browsing public UI
- **WHEN** an attendee uses the default route or attendee portal
- **THEN** no visible menu item or shell navigation exposes the admin route
