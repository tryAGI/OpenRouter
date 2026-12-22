
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// Workspace role granted to members of the SCIM group. `viewer` is read-only for the whole workspace and `restricted_viewer` is read-only for the member’s own activity; both are available only to organizations with viewer roles enabled, and other organizations receive a 403 error.
    /// </summary>
    public readonly partial struct CreateScimGroupMappingRequestRole : global::System.IEquatable<CreateScimGroupMappingRequestRole>
    {
        /// <summary>
        ///
        /// </summary>
        public CreateScimGroupMappingRequestRole(string value)
        {
            Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        ///
        /// </summary>
        public string Value { get; }
        /// <summary>
        ///
        /// </summary>
        public static CreateScimGroupMappingRequestRole Admin { get; } = new("admin");

        /// <summary>
        ///
        /// </summary>
        public static CreateScimGroupMappingRequestRole Member { get; } = new("member");

        /// <summary>
        ///
        /// </summary>
        public static CreateScimGroupMappingRequestRole RestrictedViewer { get; } = new("restricted_viewer");

        /// <summary>
        ///
        /// </summary>
        public static CreateScimGroupMappingRequestRole Viewer { get; } = new("viewer");
        /// <summary>
        ///
        /// </summary>
        public static CreateScimGroupMappingRequestRole FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "admin" => Admin,
                "member" => Member,
                "restricted_viewer" => RestrictedViewer,
                "viewer" => Viewer,
                _ => new CreateScimGroupMappingRequestRole(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "admin" => true,
            "member" => true,
            "restricted_viewer" => true,
            "viewer" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(CreateScimGroupMappingRequestRole other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateScimGroupMappingRequestRole other && Equals(other);
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            return global::System.StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateScimGroupMappingRequestRole left, CreateScimGroupMappingRequestRole right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateScimGroupMappingRequestRole left, CreateScimGroupMappingRequestRole right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateScimGroupMappingRequestRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateScimGroupMappingRequestRole value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateScimGroupMappingRequestRole? ToEnum(string value)
        {
            return CreateScimGroupMappingRequestRole.FromValue(value);
        }
    }
}