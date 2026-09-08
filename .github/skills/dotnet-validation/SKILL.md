---
name: dotnet-validation
description: Use when creating, modifying, or reviewing validation in this .NET 9 application, especially FluentValidation validators for CQRS commands and queries. Apply when tasks involve validators, validation rules, invalid input, request validation, FluentValidation, command validation, query validation, or validation pipelines.
---

# .NET Validation

## Before implementing

1. Inspect existing validators and validation conventions in the repository.
2. Identify whether the project uses FluentValidation.
3. Check how validators are registered and executed.
4. Follow existing naming and folder conventions.

## Rules

- Keep input validation separate from command and query handlers.
- Reuse existing validation patterns where appropriate.
- Do not duplicate validation rules.
- Keep validators focused on validating input and request-level constraints.
- Do not perform complex business workflows inside validators.
- Use asynchronous validation only when validation requires asynchronous I/O.
- Provide clear validation messages when the project convention requires them.

## CQRS

When creating or modifying a Command:

1. Check whether input validation is required.
2. Check whether a validator already exists.
3. Create or update the validator following existing conventions.
4. Do not move validation logic into the handler if the validation pipeline handles it.

## Review checklist

Before completing validation changes, verify:

- The validator is registered or discoverable.
- Validation executes through the existing pipeline.
- Rules cover required and boundary cases.
- Existing tests are updated or new tests are added when appropriate.
- No validation logic was unnecessarily duplicated.