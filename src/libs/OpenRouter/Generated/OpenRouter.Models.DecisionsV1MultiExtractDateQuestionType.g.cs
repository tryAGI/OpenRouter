
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1MultiExtractDateQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        MultiExtractDate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1MultiExtractDateQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1MultiExtractDateQuestionType value)
        {
            return value switch
            {
                DecisionsV1MultiExtractDateQuestionType.MultiExtractDate => "multi_extract_date",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1MultiExtractDateQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "multi_extract_date" => DecisionsV1MultiExtractDateQuestionType.MultiExtractDate,
                _ => null,
            };
        }
    }
}