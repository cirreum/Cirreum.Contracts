# Backlog

Deferred work for **Cirreum.Contracts**. Items here are tracked but not yet ready
to ship — either because the cost outweighs the benefit in isolation, or
because they're waiting on a forcing function (a related change, a consumer
upgrade, a coordinated multi-repo rollout).

## How this file works

- Each item is a `###` heading so it can be linked to and parsed.
- Each item declares **`SemVer:`** (`Patch` | `Minor` | `Major` | `Unspecified`),
  **`Trigger:`** (the human-readable condition that will make it ready), and
  **`Noted:`** (the date the item was added).
- The Cirreum DevOps release scripts (`PatchRelease`, `MinorRelease`,
  `MajorRelease`) surface items at-or-below the requested bump level so the
  operator can decide whether to fold them in before tagging.
- Items that ship: move from this file to `docs/CHANGELOG.md` under
  `[Unreleased]`. Items that grow into design discussions: promote to an ADR.

## Queued

### Adopt CsvHelper 34

**SemVer:** Major
**Trigger:** Decide before 7.0.0 GA, after the spike below. If it misses 7.0.0 it waits for the next major, unless CsvHelper 33 falls out of support or gains an unpatched advisory.
**Noted:** 2026-11-29

`CsvHelper` is pinned at `33.1.0` with `AutoUpdate="false"`. Version 34 is a rewrite (source-generated
mapping instead of reflection, UTF-8 parsing, immutable option records; 312 breaking API changes per its
migration guide). The `CsvHelper.Configuration` namespace is gone, so `ICsvFileBuilder` and
`ICsvFileReader` no longer compile: four of their six methods take a `CsvConfiguration` or a
`TClassMap : ClassMap<TRecord>`.

Shape of the work:

- **These interfaces.** `CsvConfiguration` → `CsvReaderOptions` / `CsvWriterOptions`. The `TClassMap`
  overloads have no equivalent — a map is a `[CsvRecordMap(typeof(T))]` partial class discovered by
  attribute, not a type argument.
- **Three implementations.** `Cirreum.Services.Server`, `Cirreum.Services.Console`, and
  `Cirreum.Services.Wasm` each ship a `CsvFileBuilder` and `CsvFileReader`.
- **Every consuming application's CSV models.** Reading a type that is neither `[CsvRecord] partial` nor
  covered by a `[CsvRecordMap]` stand-in throws `InvalidOperationException` at run time; there is no
  compile-time diagnostic for it.

Settle first, with a spike:

- Whether the generic `ReadCsvFile<T>` wrapper resolves a generated mapper for a `T` declared in another
  assembly. The guide says generated code "registers itself" but never addresses open generic callers.
- Whether `BuildFile<TRecord>` should keep accepting any class through `CsvHelper.Linq`'s `WriteCsv`
  (writes by public members) or require a mapped type, matching the read side.

The migration doc must call out the changes that alter files without a compile error: dates are written
ISO 8601 instead of the culture's default format; the write separator is `,` rather than the culture's
list separator; computed and get-only properties are no longer written; public fields and internal
members become required columns on read; `DateTime` values ending in `Z` stay UTC; bad quoting and
short records are recovered instead of thrown; the `CsvHelperException` hierarchy is replaced by
`CsvFormatException` and standard exceptions.

Removing the pin is part of this item.
