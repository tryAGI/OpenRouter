
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelOutputModalityV2Variant5Type
    {
        /// <summary>
        ///
        /// </summary>
        Transcription,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelOutputModalityV2Variant5TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelOutputModalityV2Variant5Type value)
        {
            return value switch
            {
                ModelOutputModalityV2Variant5Type.Transcription => "transcription",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelOutputModalityV2Variant5Type? ToEnum(string value)
        {
            return value switch
            {
                "transcription" => ModelOutputModalityV2Variant5Type.Transcription,
                _ => null,
            };
        }
    }
}