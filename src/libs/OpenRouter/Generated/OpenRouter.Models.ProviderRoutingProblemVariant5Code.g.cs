
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// An allowed model in the workspace guardrail has no per-model list and no matching entry in default.
    /// </summary>
    public enum ProviderRoutingProblemVariant5Code
    {
        /// <summary>
        ///
        /// </summary>
        ModelNotServed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingProblemVariant5CodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingProblemVariant5Code value)
        {
            return value switch
            {
                ProviderRoutingProblemVariant5Code.ModelNotServed => "model_not_served",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingProblemVariant5Code? ToEnum(string value)
        {
            return value switch
            {
                "model_not_served" => ProviderRoutingProblemVariant5Code.ModelNotServed,
                _ => null,
            };
        }
    }
}