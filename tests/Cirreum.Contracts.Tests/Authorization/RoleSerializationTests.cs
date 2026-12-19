namespace Cirreum.Contracts.Tests.Authorization;

using Cirreum.Authorization;
using Cirreum.Authorization.Resources;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Roles are stored inside access entries, so every role an entry can name must read back.
/// The <c>app:</c> namespace stays closed: only the built-in roles may be read.
/// </summary>
public class RoleSerializationTests {

	private static readonly JsonSerializerOptions _stored = new() {
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
	};

	public static TheoryData<string> ApplicationRoleNames =>
		[.. ApplicationRoles.GetRoles().Select(r => r.Name)];

	[Theory]
	[MemberData(nameof(ApplicationRoleNames))]
	public void Built_in_role_reads_back_as_the_existing_instance(string name) {
		var role = ApplicationRoles.GetRoles().Single(r => r.Name == name);

		JsonSerializer.Deserialize<Role>(JsonSerializer.Serialize(role))
			.Should().BeSameAs(role);
		JsonSerializer.Deserialize<Role>(JsonSerializer.Serialize(role, _stored), _stored)
			.Should().BeSameAs(role);
	}

	[Theory]
	[InlineData("""{"Namespace":"app","Name":"superuser"}""")]
	[InlineData("""{"Namespace":"APP","Name":"superuser"}""")]
	[InlineData("""{"IsApplicationRole":false,"Namespace":"app","Name":"superuser"}""")]
	public void Unknown_application_role_is_refused(string json) {
		var read = () => JsonSerializer.Deserialize<Role>(json);

		read.Should().Throw<JsonException>().WithMessage("*app:superuser*");
	}

	[Fact]
	public void Custom_role_round_trips() {
		var role = Role.ForNamespace("sales", "lead");

		JsonSerializer.Deserialize<Role>(JsonSerializer.Serialize(role)).Should().Be(role);
		JsonSerializer.Deserialize<Role>(JsonSerializer.Serialize(role, _stored), _stored).Should().Be(role);
	}

	[Fact]
	public void Stored_format_is_unchanged() {
		JsonSerializer.Serialize(ApplicationRoles.AppAdminRole)
			.Should().Be("""{"IsApplicationRole":true,"Namespace":"app","Name":"admin"}""");
		JsonSerializer.Serialize(Role.ForNamespace("sales", "lead"), _stored)
			.Should().Be("""{"isApplicationRole":false,"namespace":"sales","name":"lead"}""");
	}

	[Fact]
	public void Unrelated_properties_are_skipped() {
		JsonSerializer.Deserialize<Role>("""{"extra":{"Name":"x","list":[1,2]},"Name":"lead","Namespace":"sales"}""")
			.Should().Be(Role.ForNamespace("sales", "lead"));
	}

	[Theory]
	[InlineData("""{}""")]
	[InlineData("""{"Namespace":"sales"}""")]
	[InlineData("""{"Name":"lead"}""")]
	[InlineData("""{"Namespace":"sales","Name":" "}""")]
	[InlineData("""{"Namespace":"sales","Name":null}""")]
	[InlineData("""{"Namespace":"sales","Name":5}""")]
	[InlineData("\"app:admin\"")]
	public void Malformed_role_is_refused_as_bad_json(string json) {
		var read = () => JsonSerializer.Deserialize<Role>(json);

		read.Should().Throw<JsonException>();
	}

	[Fact]
	public void Access_entry_naming_a_built_in_role_round_trips() {
		var entry = new AccessEntry {
			Role = ApplicationRoles.AppAdminRole,
			Permissions = [new("docs", "read")]
		};

		var restored = JsonSerializer.Deserialize<AccessEntry>(JsonSerializer.Serialize(entry, _stored), _stored)!;

		restored.Role.Should().BeSameAs(ApplicationRoles.AppAdminRole);
		restored.HasPermission(new("docs", "read")).Should().BeTrue();
	}
}
