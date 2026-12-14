# Project
- .NET 11, C# latest, nullable on. E-commerce microservices (Catalog, Basket, Ordering, Payment, Identity, Inventory, Notification, Gateway).
- Per service: Domain / Application / Infrastructure / Api. Each service owns its DB. No cross-service DB access.
- Ask before adding any NuGet package.

# Always
- 0 warnings, 0 analyzer messages. Never use `#pragma warning disable`, `[SuppressMessage]`, or `!` to silence issues.
- Match the existing style of the file being edited.
- Output only changed code with file path. No explanation unless asked "why". No README/docs unless asked.
- Ambiguous request: ask one short question instead of guessing.
