
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractDurationAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractDuration,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractDurationAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractDurationAnswerType value)
        {
            return value switch
            {
                DecisionsV1ExtractDurationAnswerType.ExtractDuration => "extract_duration",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractDurationAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "extract_duration" => DecisionsV1ExtractDurationAnswerType.ExtractDuration,
                _ => null,
            };
        }
    }
}