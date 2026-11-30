
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelOutputModalityV2Variant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelOutputModalityV2Variant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelOutputModalityV2Variant1Type value)
        {
            return value switch
            {
                ModelOutputModalityV2Variant1Type.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelOutputModalityV2Variant1Type? ToEnum(string value)
        {
            return value switch
            {
                "text" => ModelOutputModalityV2Variant1Type.Text,
                _ => null,
            };
        }
    }
}