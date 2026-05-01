## ADDED Requirements

### Requirement: The system stores events, applications, and draws in-memory
The system SHALL persist events, applications, and draw results in-memory within the running process.

#### Scenario: Data exists during process lifetime
- **WHEN** an event is created and applications are submitted
- **THEN** subsequent reads within the same process return the created event and applications

#### Scenario: Data resets on restart
- **WHEN** the process restarts
- **THEN** previously stored events/applications/draws are no longer present

### Requirement: In-memory store supports concurrent access
The system SHALL safely handle concurrent reads and writes for the same event.

#### Scenario: Concurrent submissions
- **WHEN** multiple attendees submit applications at the same time
- **THEN** all accepted applications are stored without corruption and application count reflects all accepted submissions
