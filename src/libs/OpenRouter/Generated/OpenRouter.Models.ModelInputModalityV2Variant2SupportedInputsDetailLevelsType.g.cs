
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelInputModalityV2Variant2SupportedInputsDetailLevelsType
    {
        /// <summary>
        ///
        /// </summary>
        Enum,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant2SupportedInputsDetailLevelsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant2SupportedInputsDetailLevelsType value)
        {
            return value switch
            {
                ModelInputModalityV2Variant2SupportedInputsDetailLevelsType.Enum => "enum",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsDetailLevelsType? ToEnum(string value)
        {
            return value switch
            {
                "enum" => ModelInputModalityV2Variant2SupportedInputsDetailLevelsType.Enum,
                _ => null,
            };
        }
    }
}