# GraphQL Domain Inventory

Baseline exported schemas are in `src/<domain>/apis/<Api>/schema.graphqls`; these files are generated and must not be
edited directly.

| Domain       | Subgraph schema                                          | GraphQL source directory                          |
|--------------|----------------------------------------------------------|---------------------------------------------------|
| Booking      | `src/booking/apis/Booking.Api/schema.graphqls`           | `src/booking/apis/Booking.Api/GraphQL/`           |
| Core         | `src/core/apis/Core.Api/schema.graphqls`                 | `src/core/apis/Core.Api/GraphQL/`                 |
| Customer     | `src/customer/apis/Customer.Api/schema.graphqls`         | `src/customer/apis/Customer.Api/GraphQL/`         |
| Location     | `src/location/apis/Location.Api/schema.graphqls`         | `src/location/apis/Location.Api/GraphQL/`         |
| Marketplace  | `src/marketplace/apis/Marketplace.Api/schema.graphqls`   | `src/marketplace/apis/Marketplace.Api/GraphQL/`   |
| MsTeams      | `src/msteams/apis/MsTeams.Api/schema.graphqls`           | `src/msteams/apis/MsTeams.Api/GraphQL/`           |
| Organization | `src/organization/apis/Organization.Api/schema.graphqls` | `src/organization/apis/Organization.Api/GraphQL/` |
| Slack        | `src/slack/apis/Slack.Api/schema.graphqls`               | `src/slack/apis/Slack.Api/GraphQL/`               |
| Team         | `src/team/apis/Team.Api/schema.graphqls`                 | `src/team/apis/Team.Api/GraphQL/`                 |

The generated schemas for all nine domains now have zero missing descriptions. The composed gateway, all nine domain
integration-test schemas, and the system-test schema also pass the documentation coverage checker.

| Domain       | Missing descriptions after implementation |
|--------------|------------------------------------------:|
| Booking      |                                         0 |
| Core         |                                         0 |
| Customer     |                                         0 |
| Location     |                                         0 |
| Marketplace  |                                         0 |
| MsTeams      |                                         0 |
| Organization |                                         0 |
| Slack        |                                         0 |
| Team         |                                         0 |

Counts are presence-check results from the parser-based checker; consumer-facing descriptions were also reviewed and
generalized placeholders were replaced with descriptions of the represented value or operation.
