# Cirreum.Contracts 6.3.1 — Grants on interfaces and readable application roles

## Why this release exists

A review of the authorization contracts found four defects. Two of them could let a check pass that
should have failed, so this patch is worth taking promptly.

## What changed

### Grants declared on an interface are required

```csharp
[RequiresGrant("approve")]
public interface IApprovable : IAuthorizableObject;

[RequiresGrant("write")]
public sealed record CloseInvoice : IOwnerMutateOperation, IApprovable {
    public string? OwnerId { get; set; }
}
```

`CloseInvoice` now requires both permissions. Before, the interface's declaration was ignored and only
`write` was checked. An operation whose only declaration was on an interface was always denied; it now
works as declared.

### A saved grant must name its owners

`OperationGrant` treats a `null` owner list as unrestricted. JSON without the list, or with it under
another name, therefore read as an unrestricted grant. It is now refused with a `JsonException`. The
framework does not cache unrestricted grants, and its distributed cache discards an entry it cannot
read and resolves the grant again.

### Built-in roles read back from JSON

`app:admin` and the other built-in roles could be written but not read, so a protected resource whose
access list named one could not be loaded. They now read back as the existing instances in
`ApplicationRoles`. The stored format is the same, so existing documents become readable. The `app:`
namespace stays closed: an unknown role such as `app:superuser` is refused.

### Equal remote service options have equal hash codes

A scope or redacted header listed twice gave an equal `RemoteServiceOptions` a different hash code.

## Compatibility

No member was removed or changed shape. `RoleJsonConverter` is new, and is applied to `Role` for you.

Check two things if you declare `[RequiresGrant]` on an interface:

- Callers need that permission from now on.
- The declared feature must match the domain feature of every type that implements the interface. The
  operation-only form, `[RequiresGrant("approve")]`, always does.

## See also

- `docs/CHANGELOG.md` — `[6.3.1]`
