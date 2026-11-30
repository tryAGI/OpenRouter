
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelOutputModalityV2Variant7Type
    {
        /// <summary>
        ///
        /// </summary>
        Rerank,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelOutputModalityV2Variant7TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelOutputModalityV2Variant7Type value)
        {
            return value switch
            {
                ModelOutputModalityV2Variant7Type.Rerank => "rerank",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelOutputModalityV2Variant7Type? ToEnum(string value)
        {
            return value switch
            {
                "rerank" => ModelOutputModalityV2Variant7Type.Rerank,
                _ => null,
            };
        }
    }
}