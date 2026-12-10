
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractEstimateQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractEstimate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractEstimateQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractEstimateQuestionType value)
        {
            return value switch
            {
                DecisionsV1ExtractEstimateQuestionType.ExtractEstimate => "extract_estimate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractEstimateQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "extract_estimate" => DecisionsV1ExtractEstimateQuestionType.ExtractEstimate,
                _ => null,
            };
        }
    }
}