
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum OutputItemsDiscriminatorType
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
        ComputerCall,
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
        Openrouter_advisor,
        /// <summary>
        ///
        /// </summary>
        Openrouter_applyPatch,
        /// <summary>
        ///
        /// </summary>
        Openrouter_armorBlocked,
        /// <summary>
        ///
        /// </summary>
        Openrouter_bash,
        /// <summary>
        ///
        /// </summary>
        Openrouter_browserUse,
        /// <summary>
        ///
        /// </summary>
        Openrouter_codeInterpreter,
        /// <summary>
        ///
        /// </summary>
        Openrouter_datetime,
        /// <summary>
        ///
        /// </summary>
        Openrouter_experimentalSearchModels,
        /// <summary>
        ///
        /// </summary>
        Openrouter_fileSearch,
        /// <summary>
        ///
        /// </summary>
        Openrouter_files,
        /// <summary>
        ///
        /// </summary>
        Openrouter_fusion,
        /// <summary>
        ///
        /// </summary>
        Openrouter_imageGeneration,
        /// <summary>
        ///
        /// </summary>
        Openrouter_memory,
        /// <summary>
        ///
        /// </summary>
        Openrouter_shell,
        /// <summary>
        ///
        /// </summary>
        Openrouter_subagent,
        /// <summary>
        ///
        /// </summary>
        Openrouter_textEditor,
        /// <summary>
        ///
        /// </summary>
        Openrouter_toolSearch,
        /// <summary>
        ///
        /// </summary>
        Openrouter_webFetch,
        /// <summary>
        ///
        /// </summary>
        Openrouter_webSearch,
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
        ShellCall,
        /// <summary>
        ///
        /// </summary>
        ShellCallOutput,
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
    public static class OutputItemsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OutputItemsDiscriminatorType value)
        {
            return value switch
            {
                OutputItemsDiscriminatorType.ApplyPatchCall => "apply_patch_call",
                OutputItemsDiscriminatorType.ClockCall => "clock_call",
                OutputItemsDiscriminatorType.ClockCallOutput => "clock_call_output",
                OutputItemsDiscriminatorType.CodeInterpreterCall => "code_interpreter_call",
                OutputItemsDiscriminatorType.Compaction => "compaction",
                OutputItemsDiscriminatorType.ComputerCall => "computer_call",
                OutputItemsDiscriminatorType.CurrentTimeReminder => "current_time_reminder",
                OutputItemsDiscriminatorType.CustomToolCall => "custom_tool_call",
                OutputItemsDiscriminatorType.FileSearchCall => "file_search_call",
                OutputItemsDiscriminatorType.FunctionCall => "function_call",
                OutputItemsDiscriminatorType.ImageGenerationCall => "image_generation_call",
                OutputItemsDiscriminatorType.McpApprovalRequest => "mcp_approval_request",
                OutputItemsDiscriminatorType.McpCall => "mcp_call",
                OutputItemsDiscriminatorType.McpListTools => "mcp_list_tools",
                OutputItemsDiscriminatorType.Message => "message",
                OutputItemsDiscriminatorType.Openrouter_advisor => "openrouter:advisor",
                OutputItemsDiscriminatorType.Openrouter_applyPatch => "openrouter:apply_patch",
                OutputItemsDiscriminatorType.Openrouter_armorBlocked => "openrouter:armor_blocked",
                OutputItemsDiscriminatorType.Openrouter_bash => "openrouter:bash",
                OutputItemsDiscriminatorType.Openrouter_browserUse => "openrouter:browser_use",
                OutputItemsDiscriminatorType.Openrouter_codeInterpreter => "openrouter:code_interpreter",
                OutputItemsDiscriminatorType.Openrouter_datetime => "openrouter:datetime",
                OutputItemsDiscriminatorType.Openrouter_experimentalSearchModels => "openrouter:experimental__search_models",
                OutputItemsDiscriminatorType.Openrouter_fileSearch => "openrouter:file_search",
                OutputItemsDiscriminatorType.Openrouter_files => "openrouter:files",
                OutputItemsDiscriminatorType.Openrouter_fusion => "openrouter:fusion",
                OutputItemsDiscriminatorType.Openrouter_imageGeneration => "openrouter:image_generation",
                OutputItemsDiscriminatorType.Openrouter_memory => "openrouter:memory",
                OutputItemsDiscriminatorType.Openrouter_shell => "openrouter:shell",
                OutputItemsDiscriminatorType.Openrouter_subagent => "openrouter:subagent",
                OutputItemsDiscriminatorType.Openrouter_textEditor => "openrouter:text_editor",
                OutputItemsDiscriminatorType.Openrouter_toolSearch => "openrouter:tool_search",
                OutputItemsDiscriminatorType.Openrouter_webFetch => "openrouter:web_fetch",
                OutputItemsDiscriminatorType.Openrouter_webSearch => "openrouter:web_search",
                OutputItemsDiscriminatorType.Reasoning => "reasoning",
                OutputItemsDiscriminatorType.ReasoningDeadline => "reasoning_deadline",
                OutputItemsDiscriminatorType.ShellCall => "shell_call",
                OutputItemsDiscriminatorType.ShellCallOutput => "shell_call_output",
                OutputItemsDiscriminatorType.ToolSearchCall => "tool_search_call",
                OutputItemsDiscriminatorType.VideoMetadataCall => "video_metadata_call",
                OutputItemsDiscriminatorType.VideoReadCall => "video_read_call",
                OutputItemsDiscriminatorType.WebSearchCall => "web_search_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OutputItemsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "apply_patch_call" => OutputItemsDiscriminatorType.ApplyPatchCall,
                "clock_call" => OutputItemsDiscriminatorType.ClockCall,
                "clock_call_output" => OutputItemsDiscriminatorType.ClockCallOutput,
                "code_interpreter_call" => OutputItemsDiscriminatorType.CodeInterpreterCall,
                "compaction" => OutputItemsDiscriminatorType.Compaction,
                "computer_call" => OutputItemsDiscriminatorType.ComputerCall,
                "current_time_reminder" => OutputItemsDiscriminatorType.CurrentTimeReminder,
                "custom_tool_call" => OutputItemsDiscriminatorType.CustomToolCall,
                "file_search_call" => OutputItemsDiscriminatorType.FileSearchCall,
                "function_call" => OutputItemsDiscriminatorType.FunctionCall,
                "image_generation_call" => OutputItemsDiscriminatorType.ImageGenerationCall,
                "mcp_approval_request" => OutputItemsDiscriminatorType.McpApprovalRequest,
                "mcp_call" => OutputItemsDiscriminatorType.McpCall,
                "mcp_list_tools" => OutputItemsDiscriminatorType.McpListTools,
                "message" => OutputItemsDiscriminatorType.Message,
                "openrouter:advisor" => OutputItemsDiscriminatorType.Openrouter_advisor,
                "openrouter:apply_patch" => OutputItemsDiscriminatorType.Openrouter_applyPatch,
                "openrouter:armor_blocked" => OutputItemsDiscriminatorType.Openrouter_armorBlocked,
                "openrouter:bash" => OutputItemsDiscriminatorType.Openrouter_bash,
                "openrouter:browser_use" => OutputItemsDiscriminatorType.Openrouter_browserUse,
                "openrouter:code_interpreter" => OutputItemsDiscriminatorType.Openrouter_codeInterpreter,
                "openrouter:datetime" => OutputItemsDiscriminatorType.Openrouter_datetime,
                "openrouter:experimental__search_models" => OutputItemsDiscriminatorType.Openrouter_experimentalSearchModels,
                "openrouter:file_search" => OutputItemsDiscriminatorType.Openrouter_fileSearch,
                "openrouter:files" => OutputItemsDiscriminatorType.Openrouter_files,
                "openrouter:fusion" => OutputItemsDiscriminatorType.Openrouter_fusion,
                "openrouter:image_generation" => OutputItemsDiscriminatorType.Openrouter_imageGeneration,
                "openrouter:memory" => OutputItemsDiscriminatorType.Openrouter_memory,
                "openrouter:shell" => OutputItemsDiscriminatorType.Openrouter_shell,
                "openrouter:subagent" => OutputItemsDiscriminatorType.Openrouter_subagent,
                "openrouter:text_editor" => OutputItemsDiscriminatorType.Openrouter_textEditor,
                "openrouter:tool_search" => OutputItemsDiscriminatorType.Openrouter_toolSearch,
                "openrouter:web_fetch" => OutputItemsDiscriminatorType.Openrouter_webFetch,
                "openrouter:web_search" => OutputItemsDiscriminatorType.Openrouter_webSearch,
                "reasoning" => OutputItemsDiscriminatorType.Reasoning,
                "reasoning_deadline" => OutputItemsDiscriminatorType.ReasoningDeadline,
                "shell_call" => OutputItemsDiscriminatorType.ShellCall,
                "shell_call_output" => OutputItemsDiscriminatorType.ShellCallOutput,
                "tool_search_call" => OutputItemsDiscriminatorType.ToolSearchCall,
                "video_metadata_call" => OutputItemsDiscriminatorType.VideoMetadataCall,
                "video_read_call" => OutputItemsDiscriminatorType.VideoReadCall,
                "web_search_call" => OutputItemsDiscriminatorType.WebSearchCall,
                _ => null,
            };
        }
    }
}