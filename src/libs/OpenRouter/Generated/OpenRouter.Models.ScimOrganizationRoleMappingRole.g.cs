
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// Organization role granted to members of the mapped SCIM group. `viewer` grants read-only organization access and is available only to organizations with viewer roles enabled; other organizations receive a 400 error.<br/>
    /// Example: member
    /// </summary>
    public readonly partial struct ScimOrganizationRoleMappingRole : global::System.IEquatable<ScimOrganizationRoleMappingRole>
    {
        /// <summary>
        ///
        /// </summary>
        public ScimOrganizationRoleMappingRole(string value)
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
        public static ScimOrganizationRoleMappingRole Admin { get; } = new("admin");

        /// <summary>
        ///
        /// </summary>
        public static ScimOrganizationRoleMappingRole Member { get; } = new("member");

        /// <summary>
        ///
        /// </summary>
        public static ScimOrganizationRoleMappingRole Viewer { get; } = new("viewer");
        /// <summary>
        ///
        /// </summary>
        public static ScimOrganizationRoleMappingRole FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "admin" => Admin,
                "member" => Member,
                "viewer" => Viewer,
                _ => new ScimOrganizationRoleMappingRole(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "admin" => true,
            "member" => true,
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
        public bool Equals(ScimOrganizationRoleMappingRole other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScimOrganizationRoleMappingRole other && Equals(other);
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
        public static bool operator ==(ScimOrganizationRoleMappingRole left, ScimOrganizationRoleMappingRole right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScimOrganizationRoleMappingRole left, ScimOrganizationRoleMappingRole right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ScimOrganizationRoleMappingRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ScimOrganizationRoleMappingRole value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ScimOrganizationRoleMappingRole? ToEnum(string value)
        {
            return ScimOrganizationRoleMappingRole.FromValue(value);
        }
    }
}