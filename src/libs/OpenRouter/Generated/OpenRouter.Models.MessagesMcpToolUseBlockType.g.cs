
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum MessagesMcpToolUseBlockType
    {
        /// <summary>
        ///
        /// </summary>
        McpToolUse,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MessagesMcpToolUseBlockTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MessagesMcpToolUseBlockType value)
        {
            return value switch
            {
                MessagesMcpToolUseBlockType.McpToolUse => "mcp_tool_use",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MessagesMcpToolUseBlockType? ToEnum(string value)
        {
            return value switch
            {
                "mcp_tool_use" => MessagesMcpToolUseBlockType.McpToolUse,
                _ => null,
            };
        }
    }
}