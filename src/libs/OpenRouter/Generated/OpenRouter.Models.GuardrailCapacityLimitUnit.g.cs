
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// Rate-limit unit: per-minute tokens (`tokens`) or requests (`requests`).<br/>
    /// Example: tokens
    /// </summary>
    public readonly partial struct GuardrailCapacityLimitUnit : global::System.IEquatable<GuardrailCapacityLimitUnit>
    {
        /// <summary>
        ///
        /// </summary>
        public GuardrailCapacityLimitUnit(string value)
        {
            Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        ///
        /// </summary>
        public string Value { get; }
        /// <summary>
        /// per-minute tokens (`tokens`) or requests (`requests`).
        /// </summary>
        public static GuardrailCapacityLimitUnit Requests { get; } = new("requests");

        /// <summary>
        /// per-minute tokens (`tokens`) or requests (`requests`).
        /// </summary>
        public static GuardrailCapacityLimitUnit Tokens { get; } = new("tokens");
        /// <summary>
        ///
        /// </summary>
        public static GuardrailCapacityLimitUnit FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "requests" => Requests,
                "tokens" => Tokens,
                _ => new GuardrailCapacityLimitUnit(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "requests" => true,
            "tokens" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(GuardrailCapacityLimitUnit other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is GuardrailCapacityLimitUnit other && Equals(other);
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
        public static bool operator ==(GuardrailCapacityLimitUnit left, GuardrailCapacityLimitUnit right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(GuardrailCapacityLimitUnit left, GuardrailCapacityLimitUnit right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GuardrailCapacityLimitUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GuardrailCapacityLimitUnit value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GuardrailCapacityLimitUnit? ToEnum(string value)
        {
            return GuardrailCapacityLimitUnit.FromValue(value);
        }
    }
}