
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum CapacityGuardrailPolicyPolicyType
    {
        /// <summary>
        ///
        /// </summary>
        RateLimit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CapacityGuardrailPolicyPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CapacityGuardrailPolicyPolicyType value)
        {
            return value switch
            {
                CapacityGuardrailPolicyPolicyType.RateLimit => "rate_limit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CapacityGuardrailPolicyPolicyType? ToEnum(string value)
        {
            return value switch
            {
                "rate_limit" => CapacityGuardrailPolicyPolicyType.RateLimit,
                _ => null,
            };
        }
    }
}