namespace Cirreum.Contracts.Tests.Authorization;

using Cirreum.Authorization;

/// <summary>
/// A permission is stored as <c>feature:operation</c> and split at the first colon, so a feature that
/// contains one would read back as a different permission.
/// </summary>
public class PermissionTests {

	[Fact]
	public void Feature_with_a_colon_is_refused() {
		var create = () => new Permission("loans:internal", "read");

		create.Should().Throw<ArgumentException>().WithParameterName("feature");
	}

	[Theory]
	[InlineData("loans", "read")]
	[InlineData("loans", "read:summary")]
	public void Accepted_permission_reads_back_unchanged(string feature, string operation) {
		var permission = new Permission(feature, operation);

		Permission.Parse(permission.ToString()).Should().Be(permission);
	}
}
