
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelInputModalityV2Variant4SupportedInputsSourcesType
    {
        /// <summary>
        ///
        /// </summary>
        Enum,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant4SupportedInputsSourcesTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant4SupportedInputsSourcesType value)
        {
            return value switch
            {
                ModelInputModalityV2Variant4SupportedInputsSourcesType.Enum => "enum",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant4SupportedInputsSourcesType? ToEnum(string value)
        {
            return value switch
            {
                "enum" => ModelInputModalityV2Variant4SupportedInputsSourcesType.Enum,
                _ => null,
            };
        }
    }
}