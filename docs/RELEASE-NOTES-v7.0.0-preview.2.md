# Cirreum.Contracts 7.0.0-preview.2 — Read-only profiles

The second preview of Cirreum.Contracts 7.0.0. It moves to `Cirreum.Kernel` 3.0.0-preview.2 and fixes one
tenant check.

## What's in this preview

**A handler reads its caller's profile but cannot change it.** `Profile` on `OperationContext<T>` and
`AuthorizationContext` is now `IReadOnlyUserProfile`, the type Kernel introduced for everything except
enrichment.

**`HasActiveTenant()` gives the right answer.** For a caller with no organization, `TenantId` was the text
`None` instead of `null`, so `HasActiveTenant()` was `true` for everyone. A check that relied on it always
passed, and may now refuse.

Everything in 7.0.0-preview.1 is included.

## Compatibility

Breaking: see [MIGRATION-v7.md](MIGRATION-v7.md). Take this preview and `Cirreum.Kernel` 3.0.0-preview.2
together. Preview.1 of either does not work with preview.2 of the other.

This is a prerelease; the 7.0.0 surface may still change before GA. In particular, the CSV interfaces may
move to `CsvHelper` 34.

## See also

- [MIGRATION-v7.md](MIGRATION-v7.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 7.0.0 change across the previews.
