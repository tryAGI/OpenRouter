
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelOutputModalityV2Variant9Type
    {
        /// <summary>
        ///
        /// </summary>
        Audio,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelOutputModalityV2Variant9TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelOutputModalityV2Variant9Type value)
        {
            return value switch
            {
                ModelOutputModalityV2Variant9Type.Audio => "audio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelOutputModalityV2Variant9Type? ToEnum(string value)
        {
            return value switch
            {
                "audio" => ModelOutputModalityV2Variant9Type.Audio,
                _ => null,
            };
        }
    }
}