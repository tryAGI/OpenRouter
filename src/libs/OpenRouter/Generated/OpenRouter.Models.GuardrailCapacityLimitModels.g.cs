
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Apply this limit to every model.
    /// </summary>
    public enum GuardrailCapacityLimitModels
    {
        /// <summary>
        ///
        /// </summary>
        All,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GuardrailCapacityLimitModelsExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GuardrailCapacityLimitModels value)
        {
            return value switch
            {
                GuardrailCapacityLimitModels.All => "all",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GuardrailCapacityLimitModels? ToEnum(string value)
        {
            return value switch
            {
                "all" => GuardrailCapacityLimitModels.All,
                _ => null,
            };
        }
    }
}