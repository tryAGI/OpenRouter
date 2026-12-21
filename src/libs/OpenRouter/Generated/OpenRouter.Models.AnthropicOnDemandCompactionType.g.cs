
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum AnthropicOnDemandCompactionType
    {
        /// <summary>
        ///
        /// </summary>
        Summarize,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnthropicOnDemandCompactionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnthropicOnDemandCompactionType value)
        {
            return value switch
            {
                AnthropicOnDemandCompactionType.Summarize => "summarize",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnthropicOnDemandCompactionType? ToEnum(string value)
        {
            return value switch
            {
                "summarize" => AnthropicOnDemandCompactionType.Summarize,
                _ => null,
            };
        }
    }
}