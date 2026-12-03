
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum CapacityGuardrailPolicyDetailPolicyType
    {
        /// <summary>
        ///
        /// </summary>
        RateLimit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CapacityGuardrailPolicyDetailPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CapacityGuardrailPolicyDetailPolicyType value)
        {
            return value switch
            {
                CapacityGuardrailPolicyDetailPolicyType.RateLimit => "rate_limit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CapacityGuardrailPolicyDetailPolicyType? ToEnum(string value)
        {
            return value switch
            {
                "rate_limit" => CapacityGuardrailPolicyDetailPolicyType.RateLimit,
                _ => null,
            };
        }
    }
}