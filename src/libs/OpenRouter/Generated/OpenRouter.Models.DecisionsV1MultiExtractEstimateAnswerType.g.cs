
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1MultiExtractEstimateAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        MultiExtractEstimate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1MultiExtractEstimateAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1MultiExtractEstimateAnswerType value)
        {
            return value switch
            {
                DecisionsV1MultiExtractEstimateAnswerType.MultiExtractEstimate => "multi_extract_estimate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1MultiExtractEstimateAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "multi_extract_estimate" => DecisionsV1MultiExtractEstimateAnswerType.MultiExtractEstimate,
                _ => null,
            };
        }
    }
}