
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsMultiChoiceQuestionType
    {
        /// <summary>
        ///
        /// </summary>
        MultiChoice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsMultiChoiceQuestionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsMultiChoiceQuestionType value)
        {
            return value switch
            {
                DecisionsMultiChoiceQuestionType.MultiChoice => "multi_choice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsMultiChoiceQuestionType? ToEnum(string value)
        {
            return value switch
            {
                "multi_choice" => DecisionsMultiChoiceQuestionType.MultiChoice,
                _ => null,
            };
        }
    }
}