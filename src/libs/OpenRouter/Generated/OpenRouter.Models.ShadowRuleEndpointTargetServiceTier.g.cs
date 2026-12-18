
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// The service tier the endpoint sells under, `null` for the default tier.<br/>
    /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
    /// </summary>
    public readonly partial struct ShadowRuleEndpointTargetServiceTier : global::System.IEquatable<ShadowRuleEndpointTargetServiceTier>
    {
        /// <summary>
        ///
        /// </summary>
        public ShadowRuleEndpointTargetServiceTier(string value)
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
        public static ShadowRuleEndpointTargetServiceTier Fast { get; } = new("fast");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetServiceTier Flex { get; } = new("flex");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetServiceTier Highspeed { get; } = new("highspeed");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetServiceTier Prime { get; } = new("prime");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetServiceTier Priority { get; } = new("priority");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetServiceTier Turbo { get; } = new("turbo");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetServiceTier Ultrafast { get; } = new("ultrafast");
        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetServiceTier FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "fast" => Fast,
                "flex" => Flex,
                "highspeed" => Highspeed,
                "prime" => Prime,
                "priority" => Priority,
                "turbo" => Turbo,
                "ultrafast" => Ultrafast,
                _ => new ShadowRuleEndpointTargetServiceTier(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "fast" => true,
            "flex" => true,
            "highspeed" => true,
            "prime" => true,
            "priority" => true,
            "turbo" => true,
            "ultrafast" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ShadowRuleEndpointTargetServiceTier other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ShadowRuleEndpointTargetServiceTier other && Equals(other);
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
        public static bool operator ==(ShadowRuleEndpointTargetServiceTier left, ShadowRuleEndpointTargetServiceTier right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ShadowRuleEndpointTargetServiceTier left, ShadowRuleEndpointTargetServiceTier right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ShadowRuleEndpointTargetServiceTierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ShadowRuleEndpointTargetServiceTier value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ShadowRuleEndpointTargetServiceTier? ToEnum(string value)
        {
            return ShadowRuleEndpointTargetServiceTier.FromValue(value);
        }
    }
}