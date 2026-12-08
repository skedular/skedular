# Data Model: GraphQL API Documentation

This feature introduces no persisted business data. The following are validation concepts only.

- **SchemaElement**: A Skedular-authored schema coordinate, element kind, source domain, and optional description. Kinds include type, field, argument, input field, enum value, scalar, and authored directive/argument.
- **GeneratedExclusion**: A named generated protocol or federation schema element with a reason it is outside Skedular authorship.
- **CoverageFinding**: A missing description identified by domain, schema coordinate, element kind, and generated SDL file.

No constrained persisted fields or state transitions apply.
