namespace Cirreum.Contracts.Tests.Caching;

using Cirreum.Authorization.Operations;
using Cirreum.Caching;
using Cirreum.Conductor;

/// <summary>
/// An owner lookup states its own partition, whichever interface makes it cacheable.
/// </summary>
public class CachePartitionTests {

	public sealed record CachedLookup(string? OwnerId) : IOwnerCacheableLookupOperation<string> {
		public string? OwnerId { get; set; } = OwnerId;
		public string CacheKey => "loan:1";
	}

	public sealed record LookupMadeCacheable(string? OwnerId)
		: IOwnerLookupOperation<string>, ICacheableOperation<string> {
		public string? OwnerId { get; set; } = OwnerId;
		public string CacheKey => "loan:1";
	}

	public sealed record PlainCached : ICacheableOperation<string> {
		public string CacheKey => "countries";
	}

	[Fact]
	public void Owner_lookup_is_partitioned_by_its_owner() {
		((ICachePartitioned)new CachedLookup("company-1")).CachePartition.Should().Be("owner:company-1");
		((ICachePartitioned)new LookupMadeCacheable("company-1")).CachePartition.Should().Be("owner:company-1");
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData(" ")]
	public void Lookup_without_an_owner_has_no_partition(string? ownerId) =>
		((ICachePartitioned)new CachedLookup(ownerId)).CachePartition.Should().BeNull();

	[Fact]
	public void Partition_follows_an_owner_set_later() {
		var lookup = new CachedLookup(null) { OwnerId = "company-2" };

		((ICachePartitioned)lookup).CachePartition.Should().Be("owner:company-2");
	}

	[Fact]
	public void Other_cached_operation_is_not_partitioned() =>
		((object)new PlainCached()).Should().NotBeAssignableTo<ICachePartitioned>();
}
