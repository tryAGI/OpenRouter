
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractTextQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractText,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractTextQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractTextQuestionType value)
        {
            return value switch
            {
                DecisionsV1ExtractTextQuestionType.ExtractText => "extract_text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractTextQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "extract_text" => DecisionsV1ExtractTextQuestionType.ExtractText,
                _ => null,
            };
        }
    }
}