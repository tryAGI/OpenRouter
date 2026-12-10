
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1MultiExtractEstimateQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        MultiExtractEstimate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1MultiExtractEstimateQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1MultiExtractEstimateQuestionType value)
        {
            return value switch
            {
                DecisionsV1MultiExtractEstimateQuestionType.MultiExtractEstimate => "multi_extract_estimate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1MultiExtractEstimateQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "multi_extract_estimate" => DecisionsV1MultiExtractEstimateQuestionType.MultiExtractEstimate,
                _ => null,
            };
        }
    }
}