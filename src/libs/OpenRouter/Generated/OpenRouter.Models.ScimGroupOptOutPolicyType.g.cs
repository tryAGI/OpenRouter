
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ScimGroupOptOutPolicyType : global::System.IEquatable<ScimGroupOptOutPolicyType>
    {
        /// <summary>
        ///
        /// </summary>
        public ScimGroupOptOutPolicyType(string value)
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
        public static ScimGroupOptOutPolicyType Budget { get; } = new("budget");

        /// <summary>
        ///
        /// </summary>
        public static ScimGroupOptOutPolicyType ModelAvailability { get; } = new("model_availability");

        /// <summary>
        ///
        /// </summary>
        public static ScimGroupOptOutPolicyType Moderation { get; } = new("moderation");

        /// <summary>
        ///
        /// </summary>
        public static ScimGroupOptOutPolicyType RateLimit { get; } = new("rate_limit");
        /// <summary>
        ///
        /// </summary>
        public static ScimGroupOptOutPolicyType FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "budget" => Budget,
                "model_availability" => ModelAvailability,
                "moderation" => Moderation,
                "rate_limit" => RateLimit,
                _ => new ScimGroupOptOutPolicyType(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "budget" => true,
            "model_availability" => true,
            "moderation" => true,
            "rate_limit" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ScimGroupOptOutPolicyType other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScimGroupOptOutPolicyType other && Equals(other);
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
        public static bool operator ==(ScimGroupOptOutPolicyType left, ScimGroupOptOutPolicyType right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScimGroupOptOutPolicyType left, ScimGroupOptOutPolicyType right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ScimGroupOptOutPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ScimGroupOptOutPolicyType value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ScimGroupOptOutPolicyType? ToEnum(string value)
        {
            return ScimGroupOptOutPolicyType.FromValue(value);
        }
    }
}