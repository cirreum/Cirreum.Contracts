namespace Cirreum.Contracts.Tests;

using Cirreum.Authorization;
using Cirreum.Conductor;
using Cirreum.Security;
using System.Security.Claims;

/// <summary>The tenant a handler and an authorizer see for their caller.</summary>
public class TenantTests {

	private static IUserState Caller(params Claim[] claims) {
		var user = Substitute.For<IUserState>();
		user.Profile.Returns(new UserProfile(new(new ClaimsIdentity(claims, "test")), "UTC"));
		return user;
	}

	private static IUserState Anonymous() {
		var user = Substitute.For<IUserState>();
		user.Profile.Returns(UserProfile.Anonymous);
		return user;
	}

	private static (string?, bool) InOperation(IUserState user) {
		var context = OperationContext<string>.Create(user, "payload", "GetLoan", "a", "x", 0);
		return (context.TenantId, context.HasActiveTenant());
	}

	private static (string?, bool) InAuthorization(IUserState user) {
		var context = new AuthorizationContext(user, []);
		return (context.TenantId, context.HasActiveTenant());
	}

	[Fact]
	public void Caller_with_a_tenant_claim_has_that_tenant() {
		var user = Caller(new Claim("tid", "tenant-1"));

		InOperation(user).Should().Be(("tenant-1", true));
		InAuthorization(user).Should().Be(("tenant-1", true));
	}

	[Fact]
	public void Caller_without_one_has_no_tenant() {
		foreach (var user in new[] { Caller(new Claim("sub", "user-1")), Anonymous() }) {
			InOperation(user).Should().Be((null, false));
			InAuthorization(user).Should().Be((null, false));
		}
	}

}
