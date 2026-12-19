namespace Cirreum.Contracts.Tests.Authorization;

using Cirreum.Authorization;

/// <summary>
/// Every <c>[RequiresGrant]</c> that applies to a type is required, wherever it is declared.
/// </summary>
public class RequiredGrantCacheTests {

	[RequiresGrant("widgets", "approve")]
	public interface IApprovable : IAuthorizableObject;

	public interface IFinalApprovable : IApprovable;

	public sealed record DeclaredOnInterface : IApprovable;

	public sealed record DeclaredOnInheritedInterface : IFinalApprovable;

	[RequiresGrant("widgets", "write")]
	public sealed record DeclaredOnBoth : IApprovable;

	[RequiresGrant("widgets", "approve")]
	public sealed record DeclaredTwice : IFinalApprovable;

	[RequiresGrant("widgets", "write")]
	public abstract record WriteBase : IAuthorizableObject;

	public sealed record DeclaredOnBaseClass : WriteBase, IApprovable;

	public sealed record Undeclared : IAuthorizableObject;

	private static IEnumerable<string> RequiredBy<T>() =>
		RequiredGrantCache.GetFor<T>().Select(p => p.ToString());

	[Fact]
	public void Interface_declaration_is_required() =>
		RequiredBy<DeclaredOnInterface>().Should().Equal("widgets:approve");

	[Fact]
	public void Inherited_interface_declaration_is_required() =>
		RequiredBy<DeclaredOnInheritedInterface>().Should().Equal("widgets:approve");

	[Fact]
	public void Interface_declaration_adds_to_the_types_own() =>
		RequiredBy<DeclaredOnBoth>().Should().BeEquivalentTo("widgets:write", "widgets:approve");

	[Fact]
	public void Interface_declaration_adds_to_a_base_class() =>
		RequiredBy<DeclaredOnBaseClass>().Should().BeEquivalentTo("widgets:write", "widgets:approve");

	[Fact]
	public void Repeated_declaration_is_required_once() =>
		RequiredBy<DeclaredTwice>().Should().Equal("widgets:approve");

	[Fact]
	public void Type_without_a_declaration_requires_nothing() =>
		RequiredBy<Undeclared>().Should().BeEmpty();
}
