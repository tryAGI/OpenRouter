
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum MessagesMcpToolResultBlockType
    {
        /// <summary>
        ///
        /// </summary>
        McpToolResult,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MessagesMcpToolResultBlockTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MessagesMcpToolResultBlockType value)
        {
            return value switch
            {
                MessagesMcpToolResultBlockType.McpToolResult => "mcp_tool_result",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MessagesMcpToolResultBlockType? ToEnum(string value)
        {
            return value switch
            {
                "mcp_tool_result" => MessagesMcpToolResultBlockType.McpToolResult,
                _ => null,
            };
        }
    }
}