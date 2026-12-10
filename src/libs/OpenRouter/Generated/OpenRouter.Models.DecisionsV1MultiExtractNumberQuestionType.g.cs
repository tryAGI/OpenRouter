
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1MultiExtractNumberQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        MultiExtractNumber,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1MultiExtractNumberQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1MultiExtractNumberQuestionType value)
        {
            return value switch
            {
                DecisionsV1MultiExtractNumberQuestionType.MultiExtractNumber => "multi_extract_number",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1MultiExtractNumberQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "multi_extract_number" => DecisionsV1MultiExtractNumberQuestionType.MultiExtractNumber,
                _ => null,
            };
        }
    }
}