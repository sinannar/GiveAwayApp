## ADDED Requirements

### Requirement: Attendee identity persists for the browser session
The system SHALL persist attendee identity in browser session storage until the attendee logs out or the browser session ends.

#### Scenario: Refresh browser session
- **WHEN** an attendee has already entered display name and email and refreshes the page in the same browser session
- **THEN** the system restores the attendee identity without asking again

#### Scenario: Logout clears attendee identity
- **WHEN** an attendee logs out
- **THEN** the system clears the attendee identity and joined-event state from browser session storage

### Requirement: Joined events persist for the browser session
The system SHALL persist the set of joined events in browser session storage until logout or session end.

#### Scenario: Return to portal after joining events
- **WHEN** an attendee has joined one or more events and returns to the default route in the same browser session
- **THEN** the system shows only the previously joined events for that attendee session
