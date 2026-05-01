## ADDED Requirements

### Requirement: Admin can run a randomized draw for an event
The system SHALL allow an admin to run a randomized draw for an event once applications are closed.

#### Scenario: Run draw successfully
- **WHEN** an admin runs a draw for a Closed event that has at least one application
- **THEN** the system selects winners at random according to the configured winner count

#### Scenario: Reject draw while applications are open
- **WHEN** an admin runs a draw for an Open event
- **THEN** the system rejects the request with an error indicating the event must be closed first

### Requirement: Winners are published and retrievable
The system SHALL make the draw result retrievable by clients once a draw completes.

#### Scenario: Retrieve winners after draw
- **WHEN** a client requests winners for an event with a completed draw
- **THEN** the system returns the list of winners

#### Scenario: No winners before draw
- **WHEN** a client requests winners for an event without a completed draw
- **THEN** the system returns an empty result or a not-ready indication

### Requirement: Draw is idempotent unless explicitly reset
The system SHALL not change winners if the draw operation is invoked multiple times for an event that already has a completed draw.

#### Scenario: Re-run draw after completion
- **WHEN** an admin runs a draw for an event that already has winners
- **THEN** the system returns the existing winners without modifying them
