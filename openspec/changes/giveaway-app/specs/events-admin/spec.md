## ADDED Requirements

### Requirement: Admin can create and manage giveaway events
The system SHALL allow an admin to create and update giveaway events.

#### Scenario: Create event
- **WHEN** an admin submits a create-event request with a name and scheduled time
- **THEN** the system creates a new event with a unique identifier

#### Scenario: Update event
- **WHEN** an admin updates an existing event’s editable fields
- **THEN** the system persists the updated values and returns the updated event

### Requirement: Admin can control application window
The system SHALL allow an admin to open and close applications for an event.

#### Scenario: Open applications
- **WHEN** an admin opens applications for an event in Draft or Closed state
- **THEN** the system sets the event state to Open and notifies connected clients

#### Scenario: Close applications
- **WHEN** an admin closes applications for an Open event
- **THEN** the system sets the event state to Closed and notifies connected clients

### Requirement: Admin can configure draw settings
The system SHALL allow an admin to configure draw settings for an event.

#### Scenario: Set winner count
- **WHEN** an admin sets the number of winners for an event
- **THEN** the system stores the winner count and enforces that it is greater than zero
