# Cirreum.Contracts 6.4.0 — Cached results that state their tenant

## Why this release exists

A cached owner lookup gets its tenant from `CacheKeyContext`, one object for the whole request that an
earlier step fills in. Lookups that run side by side can overwrite each other's tenant, and a lookup that
names no owner shares one entry between all tenants. This release adds what the pipeline needs to key each
result from the operation itself.

**It does not change caching on its own.** `Cirreum.Domain` applies it in a later release. Until then, name
the owner on every cached owner lookup, and do not run two of them at once in one request scope.

## What's new

### `ICachePartitioned`

```csharp
public interface ICachePartitioned {
    string? CachePartition { get; }
}
```

Every owner lookup already implements it: `IGrantableLookupBase` supplies `owner:{OwnerId}`. An operation
with no owner named has no partition, and its result must not be cached.

### `OperationContext<T>.ExtraCacheTags`

An intercept can add a tag to one operation's cached result, to clear by later:

```csharp
return await next(context with {
    ExtraCacheTags = [.. context.ExtraCacheTags, "region:west"]
}, cancellationToken);
```

A tag that depends only on the operation still belongs in its own `CacheTags`.

## What's fixed

`AuthorizationHeaderSettings.None` marks a remote service as public. It was one shared instance, so binding
configuration over options that held it gave that credential to every service declared as public. `None` is
now a new instance each time, and settings compare by value, so `== AuthorizationHeaderSettings.None` still
works.

## Compatibility

Additive; applications compile unchanged. Code that compares settings by reference should use `==`.

## See also

- `docs/CHANGELOG.md` — `[6.4.0]`
