
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1RequestQuestionsDiscriminatorType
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
        Predicate,
        /// <summary>
        ///
        /// </summary>
        Score,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1RequestQuestionsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1RequestQuestionsDiscriminatorType value)
        {
            return value switch
            {
                DecisionsV1RequestQuestionsDiscriminatorType.Box => "box",
                DecisionsV1RequestQuestionsDiscriminatorType.Choice => "choice",
                DecisionsV1RequestQuestionsDiscriminatorType.ExtractDate => "extract_date",
                DecisionsV1RequestQuestionsDiscriminatorType.ExtractDatetime => "extract_datetime",
                DecisionsV1RequestQuestionsDiscriminatorType.ExtractDuration => "extract_duration",
                DecisionsV1RequestQuestionsDiscriminatorType.ExtractEstimate => "extract_estimate",
                DecisionsV1RequestQuestionsDiscriminatorType.ExtractForecast => "extract_forecast",
                DecisionsV1RequestQuestionsDiscriminatorType.ExtractNumber => "extract_number",
                DecisionsV1RequestQuestionsDiscriminatorType.ExtractText => "extract_text",
                DecisionsV1RequestQuestionsDiscriminatorType.ExtractTime => "extract_time",
                DecisionsV1RequestQuestionsDiscriminatorType.MultiChoice => "multi_choice",
                DecisionsV1RequestQuestionsDiscriminatorType.MultiExtractDate => "multi_extract_date",
                DecisionsV1RequestQuestionsDiscriminatorType.MultiExtractNumber => "multi_extract_number",
                DecisionsV1RequestQuestionsDiscriminatorType.MultiExtractText => "multi_extract_text",
                DecisionsV1RequestQuestionsDiscriminatorType.Noul => "noul",
                DecisionsV1RequestQuestionsDiscriminatorType.Predicate => "predicate",
                DecisionsV1RequestQuestionsDiscriminatorType.Score => "score",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1RequestQuestionsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "box" => DecisionsV1RequestQuestionsDiscriminatorType.Box,
                "choice" => DecisionsV1RequestQuestionsDiscriminatorType.Choice,
                "extract_date" => DecisionsV1RequestQuestionsDiscriminatorType.ExtractDate,
                "extract_datetime" => DecisionsV1RequestQuestionsDiscriminatorType.ExtractDatetime,
                "extract_duration" => DecisionsV1RequestQuestionsDiscriminatorType.ExtractDuration,
                "extract_estimate" => DecisionsV1RequestQuestionsDiscriminatorType.ExtractEstimate,
                "extract_forecast" => DecisionsV1RequestQuestionsDiscriminatorType.ExtractForecast,
                "extract_number" => DecisionsV1RequestQuestionsDiscriminatorType.ExtractNumber,
                "extract_text" => DecisionsV1RequestQuestionsDiscriminatorType.ExtractText,
                "extract_time" => DecisionsV1RequestQuestionsDiscriminatorType.ExtractTime,
                "multi_choice" => DecisionsV1RequestQuestionsDiscriminatorType.MultiChoice,
                "multi_extract_date" => DecisionsV1RequestQuestionsDiscriminatorType.MultiExtractDate,
                "multi_extract_number" => DecisionsV1RequestQuestionsDiscriminatorType.MultiExtractNumber,
                "multi_extract_text" => DecisionsV1RequestQuestionsDiscriminatorType.MultiExtractText,
                "noul" => DecisionsV1RequestQuestionsDiscriminatorType.Noul,
                "predicate" => DecisionsV1RequestQuestionsDiscriminatorType.Predicate,
                "score" => DecisionsV1RequestQuestionsDiscriminatorType.Score,
                _ => null,
            };
        }
    }
}