
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum BaseResponsesResultOutputItemDiscriminatorType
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
    public static class BaseResponsesResultOutputItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BaseResponsesResultOutputItemDiscriminatorType value)
        {
            return value switch
            {
                BaseResponsesResultOutputItemDiscriminatorType.ApplyPatchCall => "apply_patch_call",
                BaseResponsesResultOutputItemDiscriminatorType.ClockCall => "clock_call",
                BaseResponsesResultOutputItemDiscriminatorType.ClockCallOutput => "clock_call_output",
                BaseResponsesResultOutputItemDiscriminatorType.CodeInterpreterCall => "code_interpreter_call",
                BaseResponsesResultOutputItemDiscriminatorType.Compaction => "compaction",
                BaseResponsesResultOutputItemDiscriminatorType.CurrentTimeReminder => "current_time_reminder",
                BaseResponsesResultOutputItemDiscriminatorType.CustomToolCall => "custom_tool_call",
                BaseResponsesResultOutputItemDiscriminatorType.FileSearchCall => "file_search_call",
                BaseResponsesResultOutputItemDiscriminatorType.FunctionCall => "function_call",
                BaseResponsesResultOutputItemDiscriminatorType.ImageGenerationCall => "image_generation_call",
                BaseResponsesResultOutputItemDiscriminatorType.McpApprovalRequest => "mcp_approval_request",
                BaseResponsesResultOutputItemDiscriminatorType.McpCall => "mcp_call",
                BaseResponsesResultOutputItemDiscriminatorType.McpListTools => "mcp_list_tools",
                BaseResponsesResultOutputItemDiscriminatorType.Message => "message",
                BaseResponsesResultOutputItemDiscriminatorType.Reasoning => "reasoning",
                BaseResponsesResultOutputItemDiscriminatorType.ReasoningDeadline => "reasoning_deadline",
                BaseResponsesResultOutputItemDiscriminatorType.ToolSearchCall => "tool_search_call",
                BaseResponsesResultOutputItemDiscriminatorType.VideoMetadataCall => "video_metadata_call",
                BaseResponsesResultOutputItemDiscriminatorType.VideoReadCall => "video_read_call",
                BaseResponsesResultOutputItemDiscriminatorType.WebSearchCall => "web_search_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BaseResponsesResultOutputItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "apply_patch_call" => BaseResponsesResultOutputItemDiscriminatorType.ApplyPatchCall,
                "clock_call" => BaseResponsesResultOutputItemDiscriminatorType.ClockCall,
                "clock_call_output" => BaseResponsesResultOutputItemDiscriminatorType.ClockCallOutput,
                "code_interpreter_call" => BaseResponsesResultOutputItemDiscriminatorType.CodeInterpreterCall,
                "compaction" => BaseResponsesResultOutputItemDiscriminatorType.Compaction,
                "current_time_reminder" => BaseResponsesResultOutputItemDiscriminatorType.CurrentTimeReminder,
                "custom_tool_call" => BaseResponsesResultOutputItemDiscriminatorType.CustomToolCall,
                "file_search_call" => BaseResponsesResultOutputItemDiscriminatorType.FileSearchCall,
                "function_call" => BaseResponsesResultOutputItemDiscriminatorType.FunctionCall,
                "image_generation_call" => BaseResponsesResultOutputItemDiscriminatorType.ImageGenerationCall,
                "mcp_approval_request" => BaseResponsesResultOutputItemDiscriminatorType.McpApprovalRequest,
                "mcp_call" => BaseResponsesResultOutputItemDiscriminatorType.McpCall,
                "mcp_list_tools" => BaseResponsesResultOutputItemDiscriminatorType.McpListTools,
                "message" => BaseResponsesResultOutputItemDiscriminatorType.Message,
                "reasoning" => BaseResponsesResultOutputItemDiscriminatorType.Reasoning,
                "reasoning_deadline" => BaseResponsesResultOutputItemDiscriminatorType.ReasoningDeadline,
                "tool_search_call" => BaseResponsesResultOutputItemDiscriminatorType.ToolSearchCall,
                "video_metadata_call" => BaseResponsesResultOutputItemDiscriminatorType.VideoMetadataCall,
                "video_read_call" => BaseResponsesResultOutputItemDiscriminatorType.VideoReadCall,
                "web_search_call" => BaseResponsesResultOutputItemDiscriminatorType.WebSearchCall,
                _ => null,
            };
        }
    }
}