# Feature Specification: GraphQL API Documentation

**Feature Branch**: `[051-graphql-api-documentation]`

**Created**: 2026-12-08

**Status**: Draft

## Clarifications

### Session 2026-12-08

- Q: Should descriptions also document authorization requirements, side effects, and important validation rules whenever they apply? → A: Yes. Document relevant authorization, side effects, and constraints when they affect how a consumer should call or interpret an operation; keep simple fields concise.
- Q: Should the completion check require descriptions in both the generated domain schemas and the composed gateway schema? → A: Yes. Require complete coverage in both domain and gateway schemas.
- Q: Should the descriptions and coverage check include federation-generated fields such as `__typename` and `_entities`, or only Skedular-authored API elements? → A: Cover Skedular-authored elements; explicitly list generated protocol and federation elements as exclusions.
- Q: What rule should determine whether a GraphQL description is meaningful enough to pass the coverage check? → A: It must explain the element's purpose in clear language; operation descriptions must also include relevant authorization, side effects, validation rules, or constraints. Descriptions that only restate the element's name do not qualify.
- Q: Should the coverage checker treat subscription fields and their arguments as required documentation, even if no current domain exposes subscriptions? → A: Yes. Require descriptions for subscription roots, fields, and arguments whenever present.
- Q: Should the final documentation review cover every authoritative GraphQL source, including type configuration and files outside each `GraphQL/` folder? → A: Yes. Review every authoritative source that contributes to each generated schema.
- Q: Should the spec’s schema-element definition explicitly include input fields and authored directive arguments, alongside the other documented elements? → A: Yes. Include both input fields and authored directive arguments.
- Q: Should the coverage-checker task explicitly name subscription roots, fields, and arguments among the elements it must check? → A: Yes. Name subscription roots, fields, and arguments explicitly.
- Q: Should the coverage checker verify that descriptions are present, while reviewers assess whether the wording is useful and accurate? → A: Yes. Automate presence and scope checks; use the final review to assess description quality.

**Input**: User description: "We need to start going through all domains and all GraphQL APIs and make sure all GraphQL types, methods, mutations, queries, enum types, subscriptions, everything is documented and commented, and the generated schema contains them."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Understand any GraphQL operation (Priority: P1)

An API consumer can inspect any Skedular GraphQL schema and understand each available query, mutation, subscription, input, output, field, argument, and enum choice.

**Why this priority**: Clear contracts are required before customers and AI harnesses can use the APIs reliably.

**Independent Test**: Inspect each domain's exported schema and confirm every exposed schema element has a useful description.

**Acceptance Scenarios**:

1. **Given** a consumer opens a generated domain schema, **When** they inspect a type or field, **Then** a meaningful description explains its purpose and behavior.
2. **Given** a consumer inspects an enum, **When** they review its values, **Then** each value's meaning is described.

---

### User Story 2 - Rely on generated gateway documentation (Priority: P1)

A consumer of the federated GraphQL API can discover the same descriptions in the composed gateway schema as in each domain schema.

**Why this priority**: Most clients use the gateway, so descriptions must survive schema generation and composition.

**Independent Test**: Regenerate all GraphQL outputs and compare domain descriptions with the composed schema.

**Acceptance Scenarios**:

1. **Given** documented domain schemas, **When** the schema generation workflow runs, **Then** generated subgraph, gateway, and test schemas contain the descriptions.
2. **Given** a new GraphQL element is added later, **When** documentation coverage is checked, **Then** missing descriptions are reported before completion.

---

### User Story 3 - Maintain documentation across domains (Priority: P2)

API maintainers can identify undocumented elements across every GraphQL domain and keep source descriptions and generated schemas aligned.

**Why this priority**: Coverage spans many domains and must remain complete as the API evolves.

**Independent Test**: Run a repeatable coverage report across all domain schemas and verify it identifies intentional exclusions separately from missing documentation.

**Acceptance Scenarios**:

1. **Given** all GraphQL domain sources, **When** maintainers run the coverage check, **Then** it reports undocumented schema elements by domain and element.

### Edge Cases

- A composed schema element is contributed by multiple subgraphs and must retain an appropriate description.
- Framework or federation directives and built-in scalars may be generated and should be distinguished from Skedular-owned API elements.
- Deprecated or internal fields still need descriptions unless explicitly excluded by a documented rule.
- A subscription root or operation may not currently exist in a domain; future additions must be covered automatically.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Every Skedular-owned GraphQL object, interface, input object, enum, enum value, and custom scalar MUST have a meaningful description.
- **FR-002**: Every Skedular-owned query, mutation, subscription, field, input field, argument, and directive argument MUST have a meaningful description.
- **FR-003**: Descriptions MUST explain the element's purpose in clear language. Operation descriptions MUST also include relevant authorization requirements, side effects, validation rules, or constraints. Descriptions MUST NOT merely repeat the identifier. Simple fields SHOULD remain concise.
- **FR-004**: Documentation MUST be authored in authoritative source definitions and MUST NOT be added by hand to generated schema outputs.
- **FR-005**: The established GraphQL generation workflow MUST propagate documentation into subgraph, composed gateway, and generated test schemas; coverage MUST be complete in both each domain schema and the composed gateway schema.
- **FR-006**: A repeatable coverage check MUST identify missing descriptions across all GraphQL domains and schema element kinds, including subscription roots, fields, and arguments whenever present.
- **FR-007**: Framework- and federation-generated elements outside Skedular's ownership MUST be excluded through explicit coverage rules, not silently counted as documented.
- **FR-008**: All existing GraphQL domains in the repository MUST be included; no domain may be considered complete based only on the composed schema.

### Key Entities *(include if feature involves data)*

- **GraphQL schema element**: A consumer-visible type, field, operation, argument, input field, enum value, scalar, authored directive, or authored directive argument in a domain or composed schema.
- **Schema description**: Human-readable documentation attached to a schema element in the authoritative source and propagated into generated schemas.
- **Coverage report**: A repeatable inventory of documented and undocumented elements, grouped by domain and element kind.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% of in-scope Skedular-owned elements in every domain schema have meaningful descriptions.
- **SC-002**: 100% of in-scope elements in both domain schemas and the composed gateway schema have meaningful descriptions.
- **SC-003**: A coverage check reports zero undocumented in-scope elements across all domains.
- **SC-004**: Consumers can use schema documentation to distinguish read operations, state-changing operations, inputs, outputs, and enum choices without consulting implementation code for basic contract meaning.

## Assumptions

- All current domain GraphQL APIs and the federated gateway are in scope.
- Documentation follows the existing source-of-truth and generation rules in repository guidance.
- Federation-generated fields, directives, and standard built-in types outside Skedular's ownership are excluded from documentation coverage; exclusions are explicit and auditable.
- The work is delivered domain by domain, with Customer as the initial full-coverage domain, followed by the remaining domains.
