
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct DeleteScimGroupPolicyOptOutPolicyType : global::System.IEquatable<DeleteScimGroupPolicyOptOutPolicyType>
    {
        /// <summary>
        ///
        /// </summary>
        public DeleteScimGroupPolicyOptOutPolicyType(string value)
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
        public static DeleteScimGroupPolicyOptOutPolicyType Budget { get; } = new("budget");

        /// <summary>
        ///
        /// </summary>
        public static DeleteScimGroupPolicyOptOutPolicyType ModelAvailability { get; } = new("model_availability");

        /// <summary>
        ///
        /// </summary>
        public static DeleteScimGroupPolicyOptOutPolicyType Moderation { get; } = new("moderation");

        /// <summary>
        ///
        /// </summary>
        public static DeleteScimGroupPolicyOptOutPolicyType RateLimit { get; } = new("rate_limit");
        /// <summary>
        ///
        /// </summary>
        public static DeleteScimGroupPolicyOptOutPolicyType FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "budget" => Budget,
                "model_availability" => ModelAvailability,
                "moderation" => Moderation,
                "rate_limit" => RateLimit,
                _ => new DeleteScimGroupPolicyOptOutPolicyType(value),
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
        public bool Equals(DeleteScimGroupPolicyOptOutPolicyType other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is DeleteScimGroupPolicyOptOutPolicyType other && Equals(other);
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
        public static bool operator ==(DeleteScimGroupPolicyOptOutPolicyType left, DeleteScimGroupPolicyOptOutPolicyType right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(DeleteScimGroupPolicyOptOutPolicyType left, DeleteScimGroupPolicyOptOutPolicyType right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeleteScimGroupPolicyOptOutPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteScimGroupPolicyOptOutPolicyType value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteScimGroupPolicyOptOutPolicyType? ToEnum(string value)
        {
            return DeleteScimGroupPolicyOptOutPolicyType.FromValue(value);
        }
    }
}