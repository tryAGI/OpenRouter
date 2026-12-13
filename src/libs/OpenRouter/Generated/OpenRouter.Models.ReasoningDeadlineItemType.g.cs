
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ReasoningDeadlineItemType
    {
        /// <summary>
        ///
        /// </summary>
        ReasoningDeadline,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReasoningDeadlineItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReasoningDeadlineItemType value)
        {
            return value switch
            {
                ReasoningDeadlineItemType.ReasoningDeadline => "reasoning_deadline",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReasoningDeadlineItemType? ToEnum(string value)
        {
            return value switch
            {
                "reasoning_deadline" => ReasoningDeadlineItemType.ReasoningDeadline,
                _ => null,
            };
        }
    }
}