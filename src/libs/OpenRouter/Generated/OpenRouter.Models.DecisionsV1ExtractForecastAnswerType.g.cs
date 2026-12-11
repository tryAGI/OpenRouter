
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractForecastAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractForecast,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractForecastAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractForecastAnswerType value)
        {
            return value switch
            {
                DecisionsV1ExtractForecastAnswerType.ExtractForecast => "extract_forecast",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractForecastAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "extract_forecast" => DecisionsV1ExtractForecastAnswerType.ExtractForecast,
                _ => null,
            };
        }
    }
}