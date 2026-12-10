
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1MultiExtractNumberAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        MultiExtractNumber,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1MultiExtractNumberAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1MultiExtractNumberAnswerType value)
        {
            return value switch
            {
                DecisionsV1MultiExtractNumberAnswerType.MultiExtractNumber => "multi_extract_number",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1MultiExtractNumberAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "multi_extract_number" => DecisionsV1MultiExtractNumberAnswerType.MultiExtractNumber,
                _ => null,
            };
        }
    }
}