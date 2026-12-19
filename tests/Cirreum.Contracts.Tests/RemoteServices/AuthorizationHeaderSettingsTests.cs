namespace Cirreum.Contracts.Tests.RemoteServices;

using Cirreum.RemoteServices;
using Cirreum.RemoteServices.Connections;

public class AuthorizationHeaderSettingsTests {

	// What configuration binding does: it sets the value on the instance it finds.
	[Fact]
	public void Setting_a_value_on_None_does_not_change_None_for_others() {
		var options = new RemoteServiceOptions("app") { AuthorizationHeader = AuthorizationHeaderSettings.None };

		options.AuthorizationHeader.Value = "token";

		AuthorizationHeaderSettings.None.HasValue.Should().BeFalse();
	}

	[Fact]
	public void Settings_compare_by_value() {
		var left = new AuthorizationHeaderSettings { Scheme = "Bearer", Value = "token" };
		var right = new AuthorizationHeaderSettings { Scheme = "Bearer", Value = "token" };
		var other = new AuthorizationHeaderSettings { Scheme = "Bearer", Value = "other" };

		left.Should().Be(right);
		left.GetHashCode().Should().Be(right.GetHashCode());
		left.Should().NotBe(other);
		(AuthorizationHeaderSettings.None == AuthorizationHeaderSettings.None).Should().BeTrue();
		(left != other).Should().BeTrue();
	}

	[Fact]
	public void Options_that_both_use_None_are_equal() {
		new RemoteServiceOptions("app") { AuthorizationHeader = AuthorizationHeaderSettings.None }
			.Should().Be(new RemoteServiceOptions("app") { AuthorizationHeader = AuthorizationHeaderSettings.None });
		new RemoteConnectionOptions("app") { AuthorizationHeader = AuthorizationHeaderSettings.None }
			.Should().Be(new RemoteConnectionOptions("app") { AuthorizationHeader = AuthorizationHeaderSettings.None });
	}
}
