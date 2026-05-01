## MODIFIED Requirements

### Requirement: Attendee can view an event and its current status
The system SHALL allow an attendee to retrieve only the events they have joined in the current browser session, along with each event’s current state.

#### Scenario: View joined open event
- **WHEN** an attendee has joined an event that is Open
- **THEN** the system shows that event in the attendee portal with its current application state

#### Scenario: Unjoined event hidden after login
- **WHEN** an attendee is already logged into the attendee portal but has not joined a specific event
- **THEN** the system does not show that event in the joined-events list

### Requirement: Attendee identity is captured before joining events
The system SHALL require attendee display name and email before an attendee can join an event.

#### Scenario: First-time attendee login
- **WHEN** a visitor enters display name and email on the default route
- **THEN** the system stores the attendee identity for the browser session and enables event joining

### Requirement: Attendee can submit an application while applications are open
The system SHALL accept attendee applications only when the event’s applications are Open, reusing the attendee identity already captured in the portal.

#### Scenario: Submit application successfully
- **WHEN** an attendee with stored display name and email joins an Open event
- **THEN** the system stores the application and adds the event to the attendee’s joined-events session state

#### Scenario: Reject application when closed
- **WHEN** an attendee tries to join a Closed or Draft event
- **THEN** the system rejects the request with an error indicating applications are not open

### Requirement: Duplicate applications are prevented for a single event
The system SHALL prevent an attendee from applying multiple times to the same event.

#### Scenario: Same attendee applies twice
- **WHEN** an attendee with the same stored email tries to join the same event again
- **THEN** the system rejects the second submission

### Requirement: Email entry is user-friendly but not restricted
The system SHALL provide common email-domain suggestions while still allowing attendees to type any valid email address.

#### Scenario: Common domain shortcut
- **WHEN** an attendee starts entering email details in the portal
- **THEN** the system offers common domains such as `gmail.com`, `outlook.com`, `hotmail.com`, and `xtra.co.nz`

#### Scenario: Custom email domain
- **WHEN** an attendee enters an email address outside the suggested domains
- **THEN** the system accepts the custom address if it is otherwise valid
