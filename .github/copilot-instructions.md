# GitHub Copilot Instructions

## Project context

- This repository contains a .NET 9 application.
- Follow the existing repository structure, architecture, naming conventions, and established implementation patterns.
- Prefer consistency with the existing codebase over introducing a new pattern or abstraction.

## Required workflow

Before implementing a non-trivial change:

1. Understand the requested outcome and identify the affected projects and files.
2. Inspect related code and similar existing implementations.
3. Identify applicable repository instructions.
4. Identify and apply the relevant skills from `.github/skills`.
5. Make the smallest focused change that satisfies the request.

Do not modify unrelated code.

## Available skills

Use skills based on task relevance. Do not load or apply unrelated skills.

### Codebase understanding
- `acquire-codebase-knowledge`: Use when repository knowledge is needed before making a change, especially for unfamiliar modules or non-trivial changes.
- Inspect existing implementations before creating new patterns.

### Feature implementation
- `breakdown-feature-implementation`: Use when implementing a non-trivial feature that should be understood and broken into implementation steps before coding.
- For small, clear changes, do not add unnecessary planning overhead.

### General .NET and C#
- `dotnet-best-practices`: Use for C# and .NET implementation, modification, and review tasks.
- `csharp-async`: Use when implementing, modifying, or reviewing asynchronous C# code.

### Architecture and design
- `dotnet-design-pattern-review`: Use when the task involves CQRS, commands, queries, handlers, application architecture, dependency boundaries, or design patterns.

### Validation
- `dotnet-validation`: Use when creating, modifying, or reviewing validators, validation rules, validation pipelines, FluentValidation, command validation, or query validation.

### Entity Framework Core
- `ef-core`: Use when working with DbContext, entities, mappings, migrations, repositories, database access, or EF Core queries.

### Testing
- `breakdown-test` and `csharp-xunit` are reserved for the dedicated testing agent.
- The implementation agent must not create, modify, expand, or run tests unless the current task explicitly requires it.
- Do not spend implementation time fixing unrelated test failures.
- If existing tests fail because of the requested production-code change, report that the dedicated testing agent should handle the test work.

## Implementation rules

- Inspect similar code before introducing a new implementation.
- Reuse existing components and patterns when appropriate.
- Avoid duplicate logic.
- Avoid unnecessary dependencies.
- Avoid unnecessary abstractions and architectural layers.
- Keep code readable, focused, and maintainable.
- Do not suppress errors or warnings without a clear reason.
- Do not leave placeholder implementations or use TODO comments instead of completing the requested implementation.

## Verification after code changes

After completing the requested production-code changes:

1. Review the modified files for obvious errors.
2. Check for compilation and code errors.
3. Build the affected project or solution when possible.
4. Fix errors caused by the implementation until the affected build succeeds.
5. Do not run or expand test suites as part of this agent's normal workflow.

The completion target for this agent is: requested code changes are complete and the affected project or solution builds without errors.

If verification cannot be completed, clearly report what could not be run and why.
