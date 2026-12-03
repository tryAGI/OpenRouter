
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateCapacityGuardrailPolicyRequestPolicyType
    {
        /// <summary>
        ///
        /// </summary>
        RateLimit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateCapacityGuardrailPolicyRequestPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCapacityGuardrailPolicyRequestPolicyType value)
        {
            return value switch
            {
                CreateCapacityGuardrailPolicyRequestPolicyType.RateLimit => "rate_limit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCapacityGuardrailPolicyRequestPolicyType? ToEnum(string value)
        {
            return value switch
            {
                "rate_limit" => CreateCapacityGuardrailPolicyRequestPolicyType.RateLimit,
                _ => null,
            };
        }
    }
}