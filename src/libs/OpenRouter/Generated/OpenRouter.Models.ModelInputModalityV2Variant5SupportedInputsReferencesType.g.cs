
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelInputModalityV2Variant5SupportedInputsReferencesType
    {
        /// <summary>
        ///
        /// </summary>
        Integer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant5SupportedInputsReferencesTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant5SupportedInputsReferencesType value)
        {
            return value switch
            {
                ModelInputModalityV2Variant5SupportedInputsReferencesType.Integer => "integer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsReferencesType? ToEnum(string value)
        {
            return value switch
            {
                "integer" => ModelInputModalityV2Variant5SupportedInputsReferencesType.Integer,
                _ => null,
            };
        }
    }
}