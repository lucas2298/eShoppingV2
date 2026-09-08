---
applyTo: "**/*Command*.cs,**/*Query*.cs,**/*Handler*.cs"
---

# Architecture and CQRS Instructions

Follow the existing application architecture and conventions.

## Before changing architecture-related code

- Inspect similar commands, queries, handlers, and use cases already present in the repository.
- Prefer existing patterns over introducing a new architectural style.
- Use the `dotnet-design-pattern-review` skill when the task involves CQRS, commands, queries, handlers, dependency boundaries, or design patterns.

## Commands

- Keep each command focused on a clear use case or state-changing intent.
- Do not place application workflow or infrastructure implementation inside the command object.
- Follow existing request and result conventions.

## Queries

- Follow the project's established read-model conventions.
- Do not modify application state from a query unless the existing architecture explicitly requires it.

## Handlers

- Keep handlers focused on coordinating the application use case.
- Do not accumulate unrelated responsibilities in a handler.
- Reuse existing domain or application services where appropriate.
- Do not introduce a new layer, pattern, or abstraction without a clear benefit.

## Validation

When creating or modifying commands or queries, determine whether request validation is required and follow the repository's validation conventions.

Use the `dotnet-validation` skill when validation is part of the task.

Do not put validation logic inside handlers when the repository already uses a dedicated validation mechanism.

## Verification

After implementation, check for errors and build the affected project or solution when possible.

Do not perform test creation or test execution as part of this instruction's normal workflow.
