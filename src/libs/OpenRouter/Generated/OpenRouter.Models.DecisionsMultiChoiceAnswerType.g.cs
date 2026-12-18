
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionsMultiChoiceAnswerType
    {
        /// <summary>
        ///
        /// </summary>
        MultiChoice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsMultiChoiceAnswerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsMultiChoiceAnswerType value)
        {
            return value switch
            {
                DecisionsMultiChoiceAnswerType.MultiChoice => "multi_choice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsMultiChoiceAnswerType? ToEnum(string value)
        {
            return value switch
            {
                "multi_choice" => DecisionsMultiChoiceAnswerType.MultiChoice,
                _ => null,
            };
        }
    }
}