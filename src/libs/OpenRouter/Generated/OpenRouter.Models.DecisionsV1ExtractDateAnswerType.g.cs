
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractDateAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractDate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractDateAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractDateAnswerType value)
        {
            return value switch
            {
                DecisionsV1ExtractDateAnswerType.ExtractDate => "extract_date",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractDateAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "extract_date" => DecisionsV1ExtractDateAnswerType.ExtractDate,
                _ => null,
            };
        }
    }
}