
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelInputModalityV2Variant3SupportedInputsSourcesType
    {
        /// <summary>
        ///
        /// </summary>
        Enum,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant3SupportedInputsSourcesTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant3SupportedInputsSourcesType value)
        {
            return value switch
            {
                ModelInputModalityV2Variant3SupportedInputsSourcesType.Enum => "enum",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant3SupportedInputsSourcesType? ToEnum(string value)
        {
            return value switch
            {
                "enum" => ModelInputModalityV2Variant3SupportedInputsSourcesType.Enum,
                _ => null,
            };
        }
    }
}