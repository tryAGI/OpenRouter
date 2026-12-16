
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum OutputItemAddedEventItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ApplyPatchCall,
        /// <summary>
        ///
        /// </summary>
        ClockCall,
        /// <summary>
        ///
        /// </summary>
        ClockCallOutput,
        /// <summary>
        ///
        /// </summary>
        CodeInterpreterCall,
        /// <summary>
        ///
        /// </summary>
        Compaction,
        /// <summary>
        ///
        /// </summary>
        CurrentTimeReminder,
        /// <summary>
        ///
        /// </summary>
        CustomToolCall,
        /// <summary>
        ///
        /// </summary>
        FileSearchCall,
        /// <summary>
        ///
        /// </summary>
        FunctionCall,
        /// <summary>
        ///
        /// </summary>
        ImageGenerationCall,
        /// <summary>
        ///
        /// </summary>
        McpApprovalRequest,
        /// <summary>
        ///
        /// </summary>
        McpCall,
        /// <summary>
        ///
        /// </summary>
        McpListTools,
        /// <summary>
        ///
        /// </summary>
        Message,
        /// <summary>
        ///
        /// </summary>
        Reasoning,
        /// <summary>
        ///
        /// </summary>
        ReasoningDeadline,
        /// <summary>
        ///
        /// </summary>
        ToolSearchCall,
        /// <summary>
        ///
        /// </summary>
        VideoMetadataCall,
        /// <summary>
        ///
        /// </summary>
        VideoReadCall,
        /// <summary>
        ///
        /// </summary>
        WebSearchCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OutputItemAddedEventItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OutputItemAddedEventItemDiscriminatorType value)
        {
            return value switch
            {
                OutputItemAddedEventItemDiscriminatorType.ApplyPatchCall => "apply_patch_call",
                OutputItemAddedEventItemDiscriminatorType.ClockCall => "clock_call",
                OutputItemAddedEventItemDiscriminatorType.ClockCallOutput => "clock_call_output",
                OutputItemAddedEventItemDiscriminatorType.CodeInterpreterCall => "code_interpreter_call",
                OutputItemAddedEventItemDiscriminatorType.Compaction => "compaction",
                OutputItemAddedEventItemDiscriminatorType.CurrentTimeReminder => "current_time_reminder",
                OutputItemAddedEventItemDiscriminatorType.CustomToolCall => "custom_tool_call",
                OutputItemAddedEventItemDiscriminatorType.FileSearchCall => "file_search_call",
                OutputItemAddedEventItemDiscriminatorType.FunctionCall => "function_call",
                OutputItemAddedEventItemDiscriminatorType.ImageGenerationCall => "image_generation_call",
                OutputItemAddedEventItemDiscriminatorType.McpApprovalRequest => "mcp_approval_request",
                OutputItemAddedEventItemDiscriminatorType.McpCall => "mcp_call",
                OutputItemAddedEventItemDiscriminatorType.McpListTools => "mcp_list_tools",
                OutputItemAddedEventItemDiscriminatorType.Message => "message",
                OutputItemAddedEventItemDiscriminatorType.Reasoning => "reasoning",
                OutputItemAddedEventItemDiscriminatorType.ReasoningDeadline => "reasoning_deadline",
                OutputItemAddedEventItemDiscriminatorType.ToolSearchCall => "tool_search_call",
                OutputItemAddedEventItemDiscriminatorType.VideoMetadataCall => "video_metadata_call",
                OutputItemAddedEventItemDiscriminatorType.VideoReadCall => "video_read_call",
                OutputItemAddedEventItemDiscriminatorType.WebSearchCall => "web_search_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OutputItemAddedEventItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "apply_patch_call" => OutputItemAddedEventItemDiscriminatorType.ApplyPatchCall,
                "clock_call" => OutputItemAddedEventItemDiscriminatorType.ClockCall,
                "clock_call_output" => OutputItemAddedEventItemDiscriminatorType.ClockCallOutput,
                "code_interpreter_call" => OutputItemAddedEventItemDiscriminatorType.CodeInterpreterCall,
                "compaction" => OutputItemAddedEventItemDiscriminatorType.Compaction,
                "current_time_reminder" => OutputItemAddedEventItemDiscriminatorType.CurrentTimeReminder,
                "custom_tool_call" => OutputItemAddedEventItemDiscriminatorType.CustomToolCall,
                "file_search_call" => OutputItemAddedEventItemDiscriminatorType.FileSearchCall,
                "function_call" => OutputItemAddedEventItemDiscriminatorType.FunctionCall,
                "image_generation_call" => OutputItemAddedEventItemDiscriminatorType.ImageGenerationCall,
                "mcp_approval_request" => OutputItemAddedEventItemDiscriminatorType.McpApprovalRequest,
                "mcp_call" => OutputItemAddedEventItemDiscriminatorType.McpCall,
                "mcp_list_tools" => OutputItemAddedEventItemDiscriminatorType.McpListTools,
                "message" => OutputItemAddedEventItemDiscriminatorType.Message,
                "reasoning" => OutputItemAddedEventItemDiscriminatorType.Reasoning,
                "reasoning_deadline" => OutputItemAddedEventItemDiscriminatorType.ReasoningDeadline,
                "tool_search_call" => OutputItemAddedEventItemDiscriminatorType.ToolSearchCall,
                "video_metadata_call" => OutputItemAddedEventItemDiscriminatorType.VideoMetadataCall,
                "video_read_call" => OutputItemAddedEventItemDiscriminatorType.VideoReadCall,
                "web_search_call" => OutputItemAddedEventItemDiscriminatorType.WebSearchCall,
                _ => null,
            };
        }
    }
}