
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelOutputModalityV2Variant8Type
    {
        /// <summary>
        ///
        /// </summary>
        Decisions,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelOutputModalityV2Variant8TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelOutputModalityV2Variant8Type value)
        {
            return value switch
            {
                ModelOutputModalityV2Variant8Type.Decisions => "decisions",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelOutputModalityV2Variant8Type? ToEnum(string value)
        {
            return value switch
            {
                "decisions" => ModelOutputModalityV2Variant8Type.Decisions,
                _ => null,
            };
        }
    }
}