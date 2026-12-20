# Cirreum.Contracts v6 → v7 Migration

## Why v7

v7 is Contracts' move to .NET 11. It also removes one type and tightens another that could mix up
tenants or permissions, and adds the identifier that links a nested operation to its caller.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on Contracts 6.x. |
| `CacheKeyContext` | Nothing for owner lookups; they state their own owner. For another kind of partition, implement `ICachePartitioned` on the operation. |
| `cacheKeyContext.SetExtraTags(tags)` | From an intercept: `next(context with { ExtraCacheTags = [.. context.ExtraCacheTags, .. tags] }, cancellationToken)` |
| `new Permission("a:b", "read")` | A feature without a colon. The operation may still contain one. |
| `UserProfile` as the type of `context.Profile` | `IReadOnlyUserProfile`. See `Cirreum.Kernel`'s v3 migration guide. |
| `context.TenantId == "None"` | `context.TenantId is null`, or `!context.HasActiveTenant()` |
| Deconstructing `OperationContext<T>` into six values | Seven: `ParentOperationId` is last. |

## New Capabilities

- **`OperationContext<T>.ParentOperationId`** names the operation that dispatched this one, or is
  `null` for an outermost operation. Together with `CorrelationId` it lets an audit record show which
  operation called which.
- **Results in a `switch`.** `Result` and `Result<T>` are union types in `Cirreum.Result` 3.0. See that
  package's migration guide.

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Build.** The compiler finds every use of `CacheKeyContext`. Both replacements are in 6.4.0, so an
   application can switch before it moves to .NET 11.
3. **Search for permissions with a colon in the feature.** This one fails at run time, with an
   `ArgumentException`. Look in `new Permission(…, …)` and in two-argument `[RequiresGrant]` attributes.
4. **Check uses of `HasActiveTenant()`.** It was `true` for every caller. A caller with no organization now
   gets `false`, so a check that always passed may start to refuse.
5. **If tests build an `OperationContext<T>`,** no change is needed: the new parameter is optional.

## What Didn't Change

- The stored JSON formats of `Permission`, `Role`, `AccessEntry` and `OperationGrant`.
- `ICsvFileBuilder` and `ICsvFileReader`, which stay on `CsvHelper` 33.

## Downstream Package Impact

Every package that references Contracts moves to `net11.0` with its own major. `Cirreum.Domain` also
replaces its use of `CacheKeyContext` and supplies `ParentOperationId`. A Domain
version built for Contracts 6.x does not run on 7.0.

Use 7.0.0-preview.2 with `Cirreum.Kernel` 3.0.0-preview.2. Preview.1 of either does not work with preview.2 of
the other.
