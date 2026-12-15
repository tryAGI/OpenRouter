
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractTextAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractText,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractTextAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractTextAnswerType value)
        {
            return value switch
            {
                DecisionsV1ExtractTextAnswerType.ExtractText => "extract_text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractTextAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "extract_text" => DecisionsV1ExtractTextAnswerType.ExtractText,
                _ => null,
            };
        }
    }
}