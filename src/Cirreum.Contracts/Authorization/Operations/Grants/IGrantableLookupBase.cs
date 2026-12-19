namespace Cirreum.Authorization.Operations.Grants;

using Cirreum.Caching;

/// <summary>
/// Base detection interface for grant-aware point-lookups. Carries the scalar
/// <c>OwnerId</c> that is checked post-fetch by the handler for existence-hiding
/// (Pattern C) or pre-flight by the grant evaluator when non-null.
/// </summary>
public interface IGrantableLookupBase : ICachePartitioned {

	/// <summary>
	/// The identifier of the owner (tenant/company). When non-null, enforced
	/// <c>OwnerId ∈ reach</c> before the handler. When null, reach is stashed on
	/// <see cref="IOperationGrantAccessor"/> and the handler checks the fetched entity's
	/// owner post-fetch.
	/// </summary>
	string? OwnerId { get; set; }

	/// <summary>
	/// The owner as a cache partition, <c>owner:{OwnerId}</c>, or <see langword="null"/> when no owner is
	/// named.
	/// </summary>
	string? ICachePartitioned.CachePartition =>
		string.IsNullOrWhiteSpace(this.OwnerId) ? null : $"owner:{this.OwnerId}";
}
