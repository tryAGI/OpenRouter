
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1ExtractDateQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        ExtractDate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractDateQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractDateQuestionType value)
        {
            return value switch
            {
                DecisionsV1ExtractDateQuestionType.ExtractDate => "extract_date",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractDateQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "extract_date" => DecisionsV1ExtractDateQuestionType.ExtractDate,
                _ => null,
            };
        }
    }
}