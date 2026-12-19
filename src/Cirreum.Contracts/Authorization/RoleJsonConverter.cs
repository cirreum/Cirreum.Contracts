namespace Cirreum.Authorization;

using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// JSON converter that writes a <see cref="Role"/> as an object with its namespace and name, and reads
/// it back.
/// </summary>
/// <remarks>
/// A role in the <see cref="Role.AppNamespace"/> namespace reads back as the matching built-in role from
/// <see cref="ApplicationRoles"/>. An unknown one is refused with a <see cref="JsonException"/>.
/// </remarks>
public sealed class RoleJsonConverter : JsonConverter<Role> {

	/// <inheritdoc/>
	public override Role Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
		if (reader.TokenType != JsonTokenType.StartObject) {
			throw new JsonException("A role must be a JSON object with a namespace and a name.");
		}

		string? @namespace = null;
		string? name = null;

		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject) {
			var property = reader.GetString();
			reader.Read();

			if (IsProperty(property, nameof(Role.Namespace), options)) {
				@namespace = ReadText(ref reader);
			} else if (IsProperty(property, nameof(Role.Name), options)) {
				name = ReadText(ref reader);
			} else {
				reader.Skip();
			}
		}

		if (string.IsNullOrWhiteSpace(@namespace) || string.IsNullOrWhiteSpace(name)) {
			throw new JsonException("A role must have a namespace and a name.");
		}

		if (!string.Equals(@namespace, Role.AppNamespace, StringComparison.OrdinalIgnoreCase)) {
			return new Role(@namespace, name);
		}

		return ApplicationRoles.GetRoles()
			.FirstOrDefault(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase))
			?? throw new JsonException($"'{Role.AppNamespace}:{name}' is not a built-in application role.");
	}

	/// <inheritdoc/>
	public override void Write(Utf8JsonWriter writer, Role value, JsonSerializerOptions options) {
		writer.WriteStartObject();
		writer.WriteBoolean(PropertyName(nameof(Role.IsApplicationRole), options), value.IsApplicationRole);
		writer.WriteString(PropertyName(nameof(Role.Namespace), options), value.Namespace);
		writer.WriteString(PropertyName(nameof(Role.Name), options), value.Name);
		writer.WriteEndObject();
	}

	private static string PropertyName(string name, JsonSerializerOptions options) =>
		options.PropertyNamingPolicy?.ConvertName(name) ?? name;

	private static bool IsProperty(string? property, string name, JsonSerializerOptions options) =>
		string.Equals(
			property,
			PropertyName(name, options),
			options.PropertyNameCaseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

	private static string? ReadText(ref Utf8JsonReader reader) => reader.TokenType switch {
		JsonTokenType.String => reader.GetString(),
		JsonTokenType.Null => null,
		_ => throw new JsonException("A role's namespace and name must be text.")
	};

}
