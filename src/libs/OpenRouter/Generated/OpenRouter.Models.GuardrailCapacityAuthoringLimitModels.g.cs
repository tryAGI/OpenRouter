
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Apply this limit to every model.
    /// </summary>
    public enum GuardrailCapacityAuthoringLimitModels
    {
        /// <summary>
        ///
        /// </summary>
        All,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GuardrailCapacityAuthoringLimitModelsExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GuardrailCapacityAuthoringLimitModels value)
        {
            return value switch
            {
                GuardrailCapacityAuthoringLimitModels.All => "all",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GuardrailCapacityAuthoringLimitModels? ToEnum(string value)
        {
            return value switch
            {
                "all" => GuardrailCapacityAuthoringLimitModels.All,
                _ => null,
            };
        }
    }
}