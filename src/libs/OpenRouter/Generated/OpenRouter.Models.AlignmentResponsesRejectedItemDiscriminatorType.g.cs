
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum AlignmentResponsesRejectedItemDiscriminatorType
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
    public static class AlignmentResponsesRejectedItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlignmentResponsesRejectedItemDiscriminatorType value)
        {
            return value switch
            {
                AlignmentResponsesRejectedItemDiscriminatorType.ApplyPatchCall => "apply_patch_call",
                AlignmentResponsesRejectedItemDiscriminatorType.ClockCall => "clock_call",
                AlignmentResponsesRejectedItemDiscriminatorType.ClockCallOutput => "clock_call_output",
                AlignmentResponsesRejectedItemDiscriminatorType.CodeInterpreterCall => "code_interpreter_call",
                AlignmentResponsesRejectedItemDiscriminatorType.Compaction => "compaction",
                AlignmentResponsesRejectedItemDiscriminatorType.CurrentTimeReminder => "current_time_reminder",
                AlignmentResponsesRejectedItemDiscriminatorType.CustomToolCall => "custom_tool_call",
                AlignmentResponsesRejectedItemDiscriminatorType.FileSearchCall => "file_search_call",
                AlignmentResponsesRejectedItemDiscriminatorType.FunctionCall => "function_call",
                AlignmentResponsesRejectedItemDiscriminatorType.ImageGenerationCall => "image_generation_call",
                AlignmentResponsesRejectedItemDiscriminatorType.McpApprovalRequest => "mcp_approval_request",
                AlignmentResponsesRejectedItemDiscriminatorType.McpCall => "mcp_call",
                AlignmentResponsesRejectedItemDiscriminatorType.McpListTools => "mcp_list_tools",
                AlignmentResponsesRejectedItemDiscriminatorType.Message => "message",
                AlignmentResponsesRejectedItemDiscriminatorType.Reasoning => "reasoning",
                AlignmentResponsesRejectedItemDiscriminatorType.ReasoningDeadline => "reasoning_deadline",
                AlignmentResponsesRejectedItemDiscriminatorType.ToolSearchCall => "tool_search_call",
                AlignmentResponsesRejectedItemDiscriminatorType.VideoMetadataCall => "video_metadata_call",
                AlignmentResponsesRejectedItemDiscriminatorType.VideoReadCall => "video_read_call",
                AlignmentResponsesRejectedItemDiscriminatorType.WebSearchCall => "web_search_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlignmentResponsesRejectedItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "apply_patch_call" => AlignmentResponsesRejectedItemDiscriminatorType.ApplyPatchCall,
                "clock_call" => AlignmentResponsesRejectedItemDiscriminatorType.ClockCall,
                "clock_call_output" => AlignmentResponsesRejectedItemDiscriminatorType.ClockCallOutput,
                "code_interpreter_call" => AlignmentResponsesRejectedItemDiscriminatorType.CodeInterpreterCall,
                "compaction" => AlignmentResponsesRejectedItemDiscriminatorType.Compaction,
                "current_time_reminder" => AlignmentResponsesRejectedItemDiscriminatorType.CurrentTimeReminder,
                "custom_tool_call" => AlignmentResponsesRejectedItemDiscriminatorType.CustomToolCall,
                "file_search_call" => AlignmentResponsesRejectedItemDiscriminatorType.FileSearchCall,
                "function_call" => AlignmentResponsesRejectedItemDiscriminatorType.FunctionCall,
                "image_generation_call" => AlignmentResponsesRejectedItemDiscriminatorType.ImageGenerationCall,
                "mcp_approval_request" => AlignmentResponsesRejectedItemDiscriminatorType.McpApprovalRequest,
                "mcp_call" => AlignmentResponsesRejectedItemDiscriminatorType.McpCall,
                "mcp_list_tools" => AlignmentResponsesRejectedItemDiscriminatorType.McpListTools,
                "message" => AlignmentResponsesRejectedItemDiscriminatorType.Message,
                "reasoning" => AlignmentResponsesRejectedItemDiscriminatorType.Reasoning,
                "reasoning_deadline" => AlignmentResponsesRejectedItemDiscriminatorType.ReasoningDeadline,
                "tool_search_call" => AlignmentResponsesRejectedItemDiscriminatorType.ToolSearchCall,
                "video_metadata_call" => AlignmentResponsesRejectedItemDiscriminatorType.VideoMetadataCall,
                "video_read_call" => AlignmentResponsesRejectedItemDiscriminatorType.VideoReadCall,
                "web_search_call" => AlignmentResponsesRejectedItemDiscriminatorType.WebSearchCall,
                _ => null,
            };
        }
    }
}