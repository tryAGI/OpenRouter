
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelInputModalityV2Variant4SupportedInputsFormatsType
    {
        /// <summary>
        ///
        /// </summary>
        Enum,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant4SupportedInputsFormatsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant4SupportedInputsFormatsType value)
        {
            return value switch
            {
                ModelInputModalityV2Variant4SupportedInputsFormatsType.Enum => "enum",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant4SupportedInputsFormatsType? ToEnum(string value)
        {
            return value switch
            {
                "enum" => ModelInputModalityV2Variant4SupportedInputsFormatsType.Enum,
                _ => null,
            };
        }
    }
}