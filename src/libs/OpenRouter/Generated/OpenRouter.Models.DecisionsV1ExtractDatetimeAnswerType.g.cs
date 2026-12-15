
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractDatetimeAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractDatetime,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractDatetimeAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractDatetimeAnswerType value)
        {
            return value switch
            {
                DecisionsV1ExtractDatetimeAnswerType.ExtractDatetime => "extract_datetime",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractDatetimeAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "extract_datetime" => DecisionsV1ExtractDatetimeAnswerType.ExtractDatetime,
                _ => null,
            };
        }
    }
}