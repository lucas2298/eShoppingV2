---
applyTo: "**/*Command*.cs,**/*Query*.cs,**/*Validator*.cs"
---

# Validation Instructions

Follow the existing validation architecture and conventions in the repository.

## Before adding or changing validation

1. Inspect existing validators and similar validation rules.
2. Identify the validation library and validation execution pipeline used by the project.
3. Follow existing naming and folder conventions.
4. Check whether equivalent validation already exists.

Use the `dotnet-validation` skill whenever the task involves validators, validation rules, validation pipelines, FluentValidation, command validation, or query validation.

## Validation rules

- Keep request and input validation separate from handlers when the architecture supports dedicated validators.
- Do not duplicate existing validation rules.
- Keep validators focused on input, request, and appropriate application-boundary constraints.
- Do not put complex business workflows inside validators.
- Follow existing error-message conventions.
- Use asynchronous validation only when asynchronous I/O is genuinely required.

## Commands and queries

When creating or modifying a command or query:

- Determine whether validation is required.
- Check whether a validator already exists.
- Create or update validation only when appropriate for the requested change and repository conventions.
- Do not duplicate validation inside the handler when an existing validation pipeline handles it.

## Verification

Verify that changed validators are discoverable by the existing validation mechanism and that the affected project or solution builds without errors.

Do not add, modify, or run tests as part of this agent's normal workflow. Test coverage is handled by the dedicated testing agent unless explicitly requested.
