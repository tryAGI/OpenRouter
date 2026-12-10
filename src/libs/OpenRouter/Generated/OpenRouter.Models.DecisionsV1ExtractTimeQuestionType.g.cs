
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractTimeQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractTime,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractTimeQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractTimeQuestionType value)
        {
            return value switch
            {
                DecisionsV1ExtractTimeQuestionType.ExtractTime => "extract_time",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractTimeQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "extract_time" => DecisionsV1ExtractTimeQuestionType.ExtractTime,
                _ => null,
            };
        }
    }
}