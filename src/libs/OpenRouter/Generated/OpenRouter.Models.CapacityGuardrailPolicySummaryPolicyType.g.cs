
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum CapacityGuardrailPolicySummaryPolicyType
    {
        /// <summary>
        ///
        /// </summary>
        RateLimit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CapacityGuardrailPolicySummaryPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CapacityGuardrailPolicySummaryPolicyType value)
        {
            return value switch
            {
                CapacityGuardrailPolicySummaryPolicyType.RateLimit => "rate_limit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CapacityGuardrailPolicySummaryPolicyType? ToEnum(string value)
        {
            return value switch
            {
                "rate_limit" => CapacityGuardrailPolicySummaryPolicyType.RateLimit,
                _ => null,
            };
        }
    }
}