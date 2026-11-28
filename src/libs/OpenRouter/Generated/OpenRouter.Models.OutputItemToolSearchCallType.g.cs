
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum OutputItemToolSearchCallType
    {
        /// <summary>
        ///
        /// </summary>
        ToolSearchCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OutputItemToolSearchCallTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OutputItemToolSearchCallType value)
        {
            return value switch
            {
                OutputItemToolSearchCallType.ToolSearchCall => "tool_search_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OutputItemToolSearchCallType? ToEnum(string value)
        {
            return value switch
            {
                "tool_search_call" => OutputItemToolSearchCallType.ToolSearchCall,
                _ => null,
            };
        }
    }
}