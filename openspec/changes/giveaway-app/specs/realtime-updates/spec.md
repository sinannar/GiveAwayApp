## ADDED Requirements

### Requirement: Clients receive realtime event lifecycle updates
The system SHALL broadcast realtime updates to connected clients when an event changes state.

#### Scenario: Event opened
- **WHEN** an admin opens applications for an event
- **THEN** connected clients subscribed to that event receive an update indicating the event is Open

#### Scenario: Event closed
- **WHEN** an admin closes applications for an event
- **THEN** connected clients subscribed to that event receive an update indicating the event is Closed

### Requirement: Clients receive realtime application count updates
The system SHALL broadcast realtime updates when the application set for an event changes.

#### Scenario: Application submitted
- **WHEN** an attendee application is accepted
- **THEN** connected clients subscribed to that event receive an update including the new application count

### Requirement: Clients receive realtime winners announcement
The system SHALL broadcast realtime updates when a draw completes.

#### Scenario: Draw completed
- **WHEN** an admin runs a draw successfully
- **THEN** connected clients subscribed to that event receive an update that includes the winners (or a winner reference that can be fetched)
