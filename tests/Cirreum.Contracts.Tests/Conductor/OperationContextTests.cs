namespace Cirreum.Contracts.Tests.Conductor;

using Cirreum.Conductor;
using Cirreum.Security;

public class OperationContextTests {

	private static OperationContext<string> Context() =>
		OperationContext<string>.Create(Substitute.For<IUserState>(), "payload", "GetLoan", "a", "x", 0);

	[Fact]
	public void Extra_cache_tags_are_empty_by_default() =>
		Context().ExtraCacheTags.Should().BeEmpty();

	[Fact]
	public void Added_tag_keeps_earlier_ones_and_leaves_the_original_unchanged() {
		var first = Context() with { ExtraCacheTags = ["tier:gold"] };

		var second = first with { ExtraCacheTags = [.. first.ExtraCacheTags, "region:west"] };

		second.ExtraCacheTags.Should().Equal("tier:gold", "region:west");
		first.ExtraCacheTags.Should().Equal("tier:gold");
		second.Timestamp.Should().Be(first.Timestamp);
	}
}
