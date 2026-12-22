
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelInputModalityV2Variant2SupportedInputsSideLengthType
    {
        /// <summary>
        ///
        /// </summary>
        Integer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant2SupportedInputsSideLengthTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant2SupportedInputsSideLengthType value)
        {
            return value switch
            {
                ModelInputModalityV2Variant2SupportedInputsSideLengthType.Integer => "integer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsSideLengthType? ToEnum(string value)
        {
            return value switch
            {
                "integer" => ModelInputModalityV2Variant2SupportedInputsSideLengthType.Integer,
                _ => null,
            };
        }
    }
}