
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsV1PredicateQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        Predicate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1PredicateQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1PredicateQuestionType value)
        {
            return value switch
            {
                DecisionsV1PredicateQuestionType.Predicate => "predicate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1PredicateQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "predicate" => DecisionsV1PredicateQuestionType.Predicate,
                _ => null,
            };
        }
    }
}