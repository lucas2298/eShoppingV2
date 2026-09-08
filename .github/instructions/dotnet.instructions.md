---
applyTo: "**/*.cs"
---

# .NET and C# Instructions

This repository targets .NET 9.

## General

- Follow the existing C# coding conventions in the repository.
- Prefer clear, idiomatic, modern C# when it improves readability and is compatible with the project.
- Keep classes, methods, and responsibilities focused.
- Avoid unnecessary abstractions.
- Prefer existing project patterns over generic examples.

## Async

When working with asynchronous code:

- Use asynchronous APIs for I/O-bound work when appropriate.
- Do not use `.Result` or `.Wait()` unless required by existing infrastructure.
- Propagate `CancellationToken` when the surrounding API and project conventions support it.
- Avoid fire-and-forget operations unless explicitly required and safely handled.

Use the `csharp-async` skill when the task materially involves asynchronous behavior.

## Dependencies

- Prefer the existing dependency injection approach.
- Do not manually instantiate services that are already managed by the dependency injection container.
- Do not add a dependency when existing project components can solve the problem.

## Error handling

- Follow the repository's existing error-handling approach.
- Do not silently swallow exceptions.
- Catch exceptions only when they can be handled meaningfully or translated according to existing project conventions.

## Before completing

Check for compilation and code errors in the modified area and build the affected project or solution when possible.

Do not create, modify, or run tests as part of normal implementation work. Test-related work belongs to the dedicated testing agent unless explicitly requested.
