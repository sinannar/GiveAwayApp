## ADDED Requirements

### Requirement: Attendee can view an event and its current status
The system SHALL allow an attendee to retrieve an event’s public details and current state.

#### Scenario: View open event
- **WHEN** an attendee requests an event that is Open
- **THEN** the system returns event details including that applications are currently accepted

#### Scenario: View closed event
- **WHEN** an attendee requests an event that is Closed
- **THEN** the system returns event details indicating applications are not accepted

### Requirement: Attendee can submit an application while applications are open
The system SHALL accept attendee applications only when the event’s applications are Open.

#### Scenario: Submit application successfully
- **WHEN** an attendee submits an application for an Open event with required fields
- **THEN** the system stores the application and returns an application identifier

#### Scenario: Reject application when closed
- **WHEN** an attendee submits an application for a Closed or Draft event
- **THEN** the system rejects the request with an error indicating applications are not open

### Requirement: Duplicate applications are prevented for a single event
The system SHALL prevent an attendee from applying multiple times to the same event.

#### Scenario: Same attendee applies twice
- **WHEN** an attendee submits an application with the same uniqueness key for the same event
- **THEN** the system rejects the second submission
