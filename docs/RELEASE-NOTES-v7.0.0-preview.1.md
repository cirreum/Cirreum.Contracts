# Cirreum.Contracts 7.0.0-preview.1 — Contracts on .NET 11

The first preview of Cirreum.Contracts 7.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 6.x, which continues to be serviced.

**Nested operations can name their caller.** `OperationContext<T>.ParentOperationId` holds the id of
the operation that dispatched this one. `Cirreum.Domain` supplies it from its own .NET 11 preview.

**`CacheKeyContext` is gone.** It held one cache key prefix for a whole request, so lookups running side by
side could overwrite each other's. Its replacements shipped in 6.4.0: `ICachePartitioned`, which every
owner lookup already implements, and `OperationContext<T>.ExtraCacheTags`.

**Permissions that read back unchanged.** A permission's feature can no longer contain a colon.

**On `Cirreum.Kernel` and `Cirreum.Result` 3.0.0 previews.** Everything in 6.4.0 is included.

## Compatibility

Breaking: see [MIGRATION-v7.md](MIGRATION-v7.md). This is a prerelease; the 7.0.0 surface may still
change before GA. In particular, the CSV interfaces may move to `CsvHelper` 34.

## See also

- [MIGRATION-v7.md](MIGRATION-v7.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 7.0.0 change across the previews.
