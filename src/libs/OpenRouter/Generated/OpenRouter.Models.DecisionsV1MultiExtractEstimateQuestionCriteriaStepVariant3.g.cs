
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1MultiExtractEstimateQuestionCriteriaStepVariant3
    {
        /// <summary>
        ///
        /// </summary>
        Year,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1MultiExtractEstimateQuestionCriteriaStepVariant3Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1MultiExtractEstimateQuestionCriteriaStepVariant3 value)
        {
            return value switch
            {
                DecisionsV1MultiExtractEstimateQuestionCriteriaStepVariant3.Year => "year",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1MultiExtractEstimateQuestionCriteriaStepVariant3? ToEnum(string value)
        {
            return value switch
            {
                "year" => DecisionsV1MultiExtractEstimateQuestionCriteriaStepVariant3.Year,
                _ => null,
            };
        }
    }
}