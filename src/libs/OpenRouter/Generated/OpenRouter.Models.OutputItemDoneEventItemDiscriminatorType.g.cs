
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum OutputItemDoneEventItemDiscriminatorType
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
    public static class OutputItemDoneEventItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OutputItemDoneEventItemDiscriminatorType value)
        {
            return value switch
            {
                OutputItemDoneEventItemDiscriminatorType.ApplyPatchCall => "apply_patch_call",
                OutputItemDoneEventItemDiscriminatorType.ClockCall => "clock_call",
                OutputItemDoneEventItemDiscriminatorType.ClockCallOutput => "clock_call_output",
                OutputItemDoneEventItemDiscriminatorType.CodeInterpreterCall => "code_interpreter_call",
                OutputItemDoneEventItemDiscriminatorType.Compaction => "compaction",
                OutputItemDoneEventItemDiscriminatorType.CurrentTimeReminder => "current_time_reminder",
                OutputItemDoneEventItemDiscriminatorType.CustomToolCall => "custom_tool_call",
                OutputItemDoneEventItemDiscriminatorType.FileSearchCall => "file_search_call",
                OutputItemDoneEventItemDiscriminatorType.FunctionCall => "function_call",
                OutputItemDoneEventItemDiscriminatorType.ImageGenerationCall => "image_generation_call",
                OutputItemDoneEventItemDiscriminatorType.McpApprovalRequest => "mcp_approval_request",
                OutputItemDoneEventItemDiscriminatorType.McpCall => "mcp_call",
                OutputItemDoneEventItemDiscriminatorType.McpListTools => "mcp_list_tools",
                OutputItemDoneEventItemDiscriminatorType.Message => "message",
                OutputItemDoneEventItemDiscriminatorType.Reasoning => "reasoning",
                OutputItemDoneEventItemDiscriminatorType.ReasoningDeadline => "reasoning_deadline",
                OutputItemDoneEventItemDiscriminatorType.ToolSearchCall => "tool_search_call",
                OutputItemDoneEventItemDiscriminatorType.VideoMetadataCall => "video_metadata_call",
                OutputItemDoneEventItemDiscriminatorType.VideoReadCall => "video_read_call",
                OutputItemDoneEventItemDiscriminatorType.WebSearchCall => "web_search_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OutputItemDoneEventItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "apply_patch_call" => OutputItemDoneEventItemDiscriminatorType.ApplyPatchCall,
                "clock_call" => OutputItemDoneEventItemDiscriminatorType.ClockCall,
                "clock_call_output" => OutputItemDoneEventItemDiscriminatorType.ClockCallOutput,
                "code_interpreter_call" => OutputItemDoneEventItemDiscriminatorType.CodeInterpreterCall,
                "compaction" => OutputItemDoneEventItemDiscriminatorType.Compaction,
                "current_time_reminder" => OutputItemDoneEventItemDiscriminatorType.CurrentTimeReminder,
                "custom_tool_call" => OutputItemDoneEventItemDiscriminatorType.CustomToolCall,
                "file_search_call" => OutputItemDoneEventItemDiscriminatorType.FileSearchCall,
                "function_call" => OutputItemDoneEventItemDiscriminatorType.FunctionCall,
                "image_generation_call" => OutputItemDoneEventItemDiscriminatorType.ImageGenerationCall,
                "mcp_approval_request" => OutputItemDoneEventItemDiscriminatorType.McpApprovalRequest,
                "mcp_call" => OutputItemDoneEventItemDiscriminatorType.McpCall,
                "mcp_list_tools" => OutputItemDoneEventItemDiscriminatorType.McpListTools,
                "message" => OutputItemDoneEventItemDiscriminatorType.Message,
                "reasoning" => OutputItemDoneEventItemDiscriminatorType.Reasoning,
                "reasoning_deadline" => OutputItemDoneEventItemDiscriminatorType.ReasoningDeadline,
                "tool_search_call" => OutputItemDoneEventItemDiscriminatorType.ToolSearchCall,
                "video_metadata_call" => OutputItemDoneEventItemDiscriminatorType.VideoMetadataCall,
                "video_read_call" => OutputItemDoneEventItemDiscriminatorType.VideoReadCall,
                "web_search_call" => OutputItemDoneEventItemDiscriminatorType.WebSearchCall,
                _ => null,
            };
        }
    }
}