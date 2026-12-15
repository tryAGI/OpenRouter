
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractNumberAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractNumber,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractNumberAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractNumberAnswerType value)
        {
            return value switch
            {
                DecisionsV1ExtractNumberAnswerType.ExtractNumber => "extract_number",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractNumberAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "extract_number" => DecisionsV1ExtractNumberAnswerType.ExtractNumber,
                _ => null,
            };
        }
    }
}