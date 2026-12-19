namespace Cirreum.Contracts.Tests.Conductor;

using Cirreum.Conductor;
using Cirreum.Security;

public class OperationContextTests {

	private static OperationContext<string> Context() =>
		OperationContext<string>.Create(Substitute.For<IUserState>(), "payload", "GetLoan", "a", "x", 0);

	[Fact]
	public void Create_records_the_enclosing_operation() {
		var context = OperationContext<string>.Create(
			Substitute.For<IUserState>(), "payload", "GetLoan", "b", "x", 0, parentOperationId: "a");

		context.OperationId.Should().Be("b");
		context.ParentOperationId.Should().Be("a");
		context.CorrelationId.Should().Be("x");
	}

	[Fact]
	public void An_outermost_operation_has_no_parent() =>
		Context().ParentOperationId.Should().BeNull();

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
