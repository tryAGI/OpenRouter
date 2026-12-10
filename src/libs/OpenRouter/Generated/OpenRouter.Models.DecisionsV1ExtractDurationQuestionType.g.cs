
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractDurationQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractDuration,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractDurationQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractDurationQuestionType value)
        {
            return value switch
            {
                DecisionsV1ExtractDurationQuestionType.ExtractDuration => "extract_duration",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractDurationQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "extract_duration" => DecisionsV1ExtractDurationQuestionType.ExtractDuration,
                _ => null,
            };
        }
    }
}