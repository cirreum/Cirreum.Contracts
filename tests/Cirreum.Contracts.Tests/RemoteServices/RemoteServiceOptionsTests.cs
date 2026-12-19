namespace Cirreum.Contracts.Tests.RemoteServices;

using Cirreum.RemoteServices;

/// <summary>
/// Scopes and redacted headers compare as case-insensitive sets, so the hash code must too.
/// </summary>
public class RemoteServiceOptionsTests {

	private static RemoteServiceOptions WithScopes(params string[] scopes) =>
		new("app", new Uri("https://api.example.com")) { ServiceScopes = [.. scopes] };

	[Theory]
	[InlineData("read", "read", "write")]
	[InlineData("READ", "read", "write")]
	[InlineData("write", "read")]
	public void Equal_scope_sets_have_equal_hash_codes(params string[] scopes) {
		var expected = WithScopes("read", "write");
		var actual = WithScopes(scopes);

		actual.Should().Be(expected);
		actual.GetHashCode().Should().Be(expected.GetHashCode());
	}

	[Fact]
	public void Equal_redacted_header_sets_have_equal_hash_codes() {
		var expected = WithScopes("read");
		var actual = WithScopes("read");
		actual.RedactedHeaders.Add("authorization");

		actual.Should().Be(expected);
		actual.GetHashCode().Should().Be(expected.GetHashCode());
	}

	[Fact]
	public void Different_scope_sets_are_not_equal() =>
		WithScopes("read").Should().NotBe(WithScopes("write"));
}
