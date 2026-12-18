
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelInputModalityV2Variant6SupportedInputsMediaPartsType
    {
        /// <summary>
        ///
        /// </summary>
        Enum,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant6SupportedInputsMediaPartsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant6SupportedInputsMediaPartsType value)
        {
            return value switch
            {
                ModelInputModalityV2Variant6SupportedInputsMediaPartsType.Enum => "enum",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsMediaPartsType? ToEnum(string value)
        {
            return value switch
            {
                "enum" => ModelInputModalityV2Variant6SupportedInputsMediaPartsType.Enum,
                _ => null,
            };
        }
    }
}