---
applyTo: "**/*DbContext*.cs,**/*Repository*.cs,**/*Configuration*.cs,**/*EntityTypeConfiguration*.cs"
---

# Entity Framework Core Instructions

Follow the repository's established EF Core and data-access conventions.

Use the `ef-core` skill whenever the task involves Entity Framework Core, including DbContext, entities, mappings, migrations, repositories, database access, or EF Core queries.

## Queries

- Inspect how the data is consumed before changing a query.
- Avoid unnecessary database round trips.
- Avoid N+1 query patterns.
- Select only the data required by the use case when appropriate.
- Use read-only query patterns consistently with repository conventions.
- Do not add `Include` statements without understanding the required object graph and query behavior.
- Avoid speculative performance optimizations.

## Data access

- Use asynchronous database APIs when appropriate.
- Respect existing transaction boundaries.
- Follow existing tracking, mapping, and repository conventions.
- Do not expose infrastructure concerns across inappropriate architectural boundaries.

## Before completing

- Check the modified data-access code for errors.
- Build the affected project or solution when possible.
- Fix implementation-caused build errors.

Do not create, modify, or run tests as part of normal implementation work. Test-related tasks are handled by the dedicated testing agent unless explicitly requested.
