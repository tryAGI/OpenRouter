
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ResponseAnswersDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Box,
        /// <summary>
        ///
        /// </summary>
        Choice,
        /// <summary>
        ///
        /// </summary>
        ExtractDate,
        /// <summary>
        ///
        /// </summary>
        ExtractDatetime,
        /// <summary>
        ///
        /// </summary>
        ExtractDuration,
        /// <summary>
        ///
        /// </summary>
        ExtractEstimate,
        /// <summary>
        ///
        /// </summary>
        ExtractForecast,
        /// <summary>
        ///
        /// </summary>
        ExtractNumber,
        /// <summary>
        ///
        /// </summary>
        ExtractText,
        /// <summary>
        ///
        /// </summary>
        ExtractTime,
        /// <summary>
        ///
        /// </summary>
        MultiChoice,
        /// <summary>
        ///
        /// </summary>
        MultiExtractDate,
        /// <summary>
        ///
        /// </summary>
        MultiExtractNumber,
        /// <summary>
        ///
        /// </summary>
        MultiExtractText,
        /// <summary>
        ///
        /// </summary>
        Noul,
        /// <summary>
        ///
        /// </summary>
        Refusal,
        /// <summary>
        ///
        /// </summary>
        Score,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ResponseAnswersDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ResponseAnswersDiscriminatorType value)
        {
            return value switch
            {
                DecisionsV1ResponseAnswersDiscriminatorType.Box => "box",
                DecisionsV1ResponseAnswersDiscriminatorType.Choice => "choice",
                DecisionsV1ResponseAnswersDiscriminatorType.ExtractDate => "extract_date",
                DecisionsV1ResponseAnswersDiscriminatorType.ExtractDatetime => "extract_datetime",
                DecisionsV1ResponseAnswersDiscriminatorType.ExtractDuration => "extract_duration",
                DecisionsV1ResponseAnswersDiscriminatorType.ExtractEstimate => "extract_estimate",
                DecisionsV1ResponseAnswersDiscriminatorType.ExtractForecast => "extract_forecast",
                DecisionsV1ResponseAnswersDiscriminatorType.ExtractNumber => "extract_number",
                DecisionsV1ResponseAnswersDiscriminatorType.ExtractText => "extract_text",
                DecisionsV1ResponseAnswersDiscriminatorType.ExtractTime => "extract_time",
                DecisionsV1ResponseAnswersDiscriminatorType.MultiChoice => "multi_choice",
                DecisionsV1ResponseAnswersDiscriminatorType.MultiExtractDate => "multi_extract_date",
                DecisionsV1ResponseAnswersDiscriminatorType.MultiExtractNumber => "multi_extract_number",
                DecisionsV1ResponseAnswersDiscriminatorType.MultiExtractText => "multi_extract_text",
                DecisionsV1ResponseAnswersDiscriminatorType.Noul => "noul",
                DecisionsV1ResponseAnswersDiscriminatorType.Refusal => "refusal",
                DecisionsV1ResponseAnswersDiscriminatorType.Score => "score",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ResponseAnswersDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "box" => DecisionsV1ResponseAnswersDiscriminatorType.Box,
                "choice" => DecisionsV1ResponseAnswersDiscriminatorType.Choice,
                "extract_date" => DecisionsV1ResponseAnswersDiscriminatorType.ExtractDate,
                "extract_datetime" => DecisionsV1ResponseAnswersDiscriminatorType.ExtractDatetime,
                "extract_duration" => DecisionsV1ResponseAnswersDiscriminatorType.ExtractDuration,
                "extract_estimate" => DecisionsV1ResponseAnswersDiscriminatorType.ExtractEstimate,
                "extract_forecast" => DecisionsV1ResponseAnswersDiscriminatorType.ExtractForecast,
                "extract_number" => DecisionsV1ResponseAnswersDiscriminatorType.ExtractNumber,
                "extract_text" => DecisionsV1ResponseAnswersDiscriminatorType.ExtractText,
                "extract_time" => DecisionsV1ResponseAnswersDiscriminatorType.ExtractTime,
                "multi_choice" => DecisionsV1ResponseAnswersDiscriminatorType.MultiChoice,
                "multi_extract_date" => DecisionsV1ResponseAnswersDiscriminatorType.MultiExtractDate,
                "multi_extract_number" => DecisionsV1ResponseAnswersDiscriminatorType.MultiExtractNumber,
                "multi_extract_text" => DecisionsV1ResponseAnswersDiscriminatorType.MultiExtractText,
                "noul" => DecisionsV1ResponseAnswersDiscriminatorType.Noul,
                "refusal" => DecisionsV1ResponseAnswersDiscriminatorType.Refusal,
                "score" => DecisionsV1ResponseAnswersDiscriminatorType.Score,
                _ => null,
            };
        }
    }
}