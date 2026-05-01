## ADDED Requirements

### Requirement: Local runs use Aspire AppHost for service discovery
The system SHALL run locally using the Aspire AppHost so services resolve via service discovery.

#### Scenario: Web calls API via service discovery
- **WHEN** the Web front end calls the API using `https+http://apiservice`
- **THEN** the call resolves and succeeds when run via AppHost

### Requirement: No hardcoded environment-specific values
The system SHALL not hardcode environment-specific values (ports, base URLs, secrets, resource names) into application code.

#### Scenario: Environment-provided configuration
- **WHEN** configuration is provided via environment variables or user-secrets
- **THEN** the system uses those values without requiring code changes

### Requirement: Deployable via Aspire CLI
The system SHALL support deployment using `aspire deploy`.

#### Scenario: Generate and deploy artifacts
- **WHEN** `aspire deploy` is executed for the AppHost
- **THEN** the deployment pipeline completes without requiring manual code edits for environment wiring
