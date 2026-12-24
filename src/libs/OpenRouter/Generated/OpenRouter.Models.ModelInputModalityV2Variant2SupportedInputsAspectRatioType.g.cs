
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelInputModalityV2Variant2SupportedInputsAspectRatioType
    {
        /// <summary>
        ///
        /// </summary>
        Range,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant2SupportedInputsAspectRatioTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant2SupportedInputsAspectRatioType value)
        {
            return value switch
            {
                ModelInputModalityV2Variant2SupportedInputsAspectRatioType.Range => "range",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsAspectRatioType? ToEnum(string value)
        {
            return value switch
            {
                "range" => ModelInputModalityV2Variant2SupportedInputsAspectRatioType.Range,
                _ => null,
            };
        }
    }
}