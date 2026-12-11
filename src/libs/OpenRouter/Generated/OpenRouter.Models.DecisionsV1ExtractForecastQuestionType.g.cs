
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractForecastQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractForecast,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractForecastQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractForecastQuestionType value)
        {
            return value switch
            {
                DecisionsV1ExtractForecastQuestionType.ExtractForecast => "extract_forecast",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "extract_forecast" => DecisionsV1ExtractForecastQuestionType.ExtractForecast,
                _ => null,
            };
        }
    }
}