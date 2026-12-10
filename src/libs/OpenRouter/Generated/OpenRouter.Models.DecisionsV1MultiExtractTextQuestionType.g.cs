
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1MultiExtractTextQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        MultiExtractText,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1MultiExtractTextQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1MultiExtractTextQuestionType value)
        {
            return value switch
            {
                DecisionsV1MultiExtractTextQuestionType.MultiExtractText => "multi_extract_text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1MultiExtractTextQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "multi_extract_text" => DecisionsV1MultiExtractTextQuestionType.MultiExtractText,
                _ => null,
            };
        }
    }
}