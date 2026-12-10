
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractTimeAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractTime,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractTimeAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractTimeAnswerType value)
        {
            return value switch
            {
                DecisionsV1ExtractTimeAnswerType.ExtractTime => "extract_time",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractTimeAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "extract_time" => DecisionsV1ExtractTimeAnswerType.ExtractTime,
                _ => null,
            };
        }
    }
}