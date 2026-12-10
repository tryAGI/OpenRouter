
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1MultiExtractDateAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        MultiExtractDate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1MultiExtractDateAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1MultiExtractDateAnswerType value)
        {
            return value switch
            {
                DecisionsV1MultiExtractDateAnswerType.MultiExtractDate => "multi_extract_date",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1MultiExtractDateAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "multi_extract_date" => DecisionsV1MultiExtractDateAnswerType.MultiExtractDate,
                _ => null,
            };
        }
    }
}