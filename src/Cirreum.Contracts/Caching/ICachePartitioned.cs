namespace Cirreum.Caching;

/// <summary>
/// An operation whose cached results belong to one partition, such as a tenant, and must never be served
/// to another.
/// </summary>
/// <remarks>
/// The operation states its own partition, so keeping partitions apart does not depend on an earlier
/// pipeline step. A step that caches results includes <see cref="CachePartition"/> in the key, adds it as
/// a tag, and does not cache when it is <see langword="null"/>.
/// </remarks>
public interface ICachePartitioned {

	/// <summary>
	/// The partition the result belongs to, or <see langword="null"/> when it is not known before the
	/// handler runs. Such a result must not be cached.
	/// </summary>
	string? CachePartition { get; }

}
