
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractForecastQuestionCriteriaStepVariant2
    {
        /// <summary>
        ///
        /// </summary>
        Month,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractForecastQuestionCriteriaStepVariant2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractForecastQuestionCriteriaStepVariant2 value)
        {
            return value switch
            {
                DecisionsV1ExtractForecastQuestionCriteriaStepVariant2.Month => "month",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaStepVariant2? ToEnum(string value)
        {
            return value switch
            {
                "month" => DecisionsV1ExtractForecastQuestionCriteriaStepVariant2.Month,
                _ => null,
            };
        }
    }
}