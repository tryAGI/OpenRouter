#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AlignmentResponsesRejectedItem : global::System.IEquatable<AlignmentResponsesRejectedItem>
    {
        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.AlignmentResponsesRejectedItemDiscriminatorType? Type { get; }

        /// <summary>
        /// Example: {"content":[{"text":"Hello! How can I help you today?","type":"output_text"}],"id":"msg-abc123","role":"assistant","status":"completed","type":"message"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputMessage? Message { get; init; }
#else
        public global::OpenRouter.OutputMessage? Message { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Message))]
#endif
        public bool IsMessage => Message != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputMessage? value)
        {
            value = Message;
            return IsMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputMessage PickMessage() => Message is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Message' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"reasoning-abc123","summary":[{"text":"Analyzed the problem using first principles","type":"summary_text"}],"type":"reasoning"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemReasoning? Reasoning { get; init; }
#else
        public global::OpenRouter.OutputItemReasoning? Reasoning { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Reasoning))]
#endif
        public bool IsReasoning => Reasoning != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickReasoning(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemReasoning? value)
        {
            value = Reasoning;
            return IsReasoning;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemReasoning PickReasoning() => Reasoning is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Reasoning' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"arguments":"{\u0022location\u0022:\u0022San Francisco\u0022,\u0022unit\u0022:\u0022celsius\u0022}","call_id":"call-abc123","id":"call-abc123","name":"get_weather","type":"function_call"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemFunctionCall? FunctionCall { get; init; }
#else
        public global::OpenRouter.OutputItemFunctionCall? FunctionCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionCall))]
#endif
        public bool IsFunctionCall => FunctionCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemFunctionCall? value)
        {
            value = FunctionCall;
            return IsFunctionCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemFunctionCall PickFunctionCall() => FunctionCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionCall' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"call_id":"call-abc123","id":"ctc-abc123","input":"*** Begin Patch\n*** End Patch","name":"apply_patch","status":"completed","type":"custom_tool_call"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemCustomToolCall? CustomToolCall { get; init; }
#else
        public global::OpenRouter.OutputItemCustomToolCall? CustomToolCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomToolCall))]
#endif
        public bool IsCustomToolCall => CustomToolCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomToolCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemCustomToolCall? value)
        {
            value = CustomToolCall;
            return IsCustomToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemCustomToolCall PickCustomToolCall() => CustomToolCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomToolCall' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"action":{"query":"OpenAI API","type":"search"},"id":"search-abc123","status":"completed","type":"web_search_call"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemWebSearchCall? WebSearchCall { get; init; }
#else
        public global::OpenRouter.OutputItemWebSearchCall? WebSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebSearchCall))]
#endif
        public bool IsWebSearchCall => WebSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemWebSearchCall? value)
        {
            value = WebSearchCall;
            return IsWebSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemWebSearchCall PickWebSearchCall() => WebSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearchCall' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"filesearch-abc123","queries":["machine learning algorithms","neural networks"],"status":"completed","type":"file_search_call"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemFileSearchCall? FileSearchCall { get; init; }
#else
        public global::OpenRouter.OutputItemFileSearchCall? FileSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileSearchCall))]
#endif
        public bool IsFileSearchCall => FileSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemFileSearchCall? value)
        {
            value = FileSearchCall;
            return IsFileSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemFileSearchCall PickFileSearchCall() => FileSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileSearchCall' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"imagegen-abc123","result":"iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk\u002BM9QDwADhgGAWjR9awAAAABJRU5ErkJggg==","status":"completed","type":"image_generation_call"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemImageGenerationCall? ImageGenerationCall { get; init; }
#else
        public global::OpenRouter.OutputItemImageGenerationCall? ImageGenerationCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ImageGenerationCall))]
#endif
        public bool IsImageGenerationCall => ImageGenerationCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImageGenerationCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemImageGenerationCall? value)
        {
            value = ImageGenerationCall;
            return IsImageGenerationCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemImageGenerationCall PickImageGenerationCall() => ImageGenerationCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImageGenerationCall' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"call_id":"call_abc123","id":"apc_abc123","operation":{"diff":"@@ function main() {\n\u002B  console.log(\u0022hi\u0022);\n }","path":"/src/main.ts","type":"update_file"},"status":"completed","type":"apply_patch_call"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemApplyPatchCall? ApplyPatchCall { get; init; }
#else
        public global::OpenRouter.OutputItemApplyPatchCall? ApplyPatchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApplyPatchCall))]
#endif
        public bool IsApplyPatchCall => ApplyPatchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApplyPatchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemApplyPatchCall? value)
        {
            value = ApplyPatchCall;
            return IsApplyPatchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemApplyPatchCall PickApplyPatchCall() => ApplyPatchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApplyPatchCall' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"code":"print(\u0022hello\u0022)","id":"ci_abc123","outputs":[{"logs":"hello\n","type":"logs"}],"status":"completed","type":"code_interpreter_call"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemCodeInterpreterCall? CodeInterpreterCall { get; init; }
#else
        public global::OpenRouter.OutputItemCodeInterpreterCall? CodeInterpreterCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CodeInterpreterCall))]
#endif
        public bool IsCodeInterpreterCall => CodeInterpreterCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCodeInterpreterCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemCodeInterpreterCall? value)
        {
            value = CodeInterpreterCall;
            return IsCodeInterpreterCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemCodeInterpreterCall PickCodeInterpreterCall() => CodeInterpreterCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CodeInterpreterCall' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"encrypted_content":"enc_abc123...","id":"cmp_abc123","type":"compaction"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemCompaction? Compaction { get; init; }
#else
        public global::OpenRouter.OutputItemCompaction? Compaction { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Compaction))]
#endif
        public bool IsCompaction => Compaction != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCompaction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemCompaction? value)
        {
            value = Compaction;
            return IsCompaction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemCompaction PickCompaction() => Compaction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Compaction' but the value was {ToString()}.");

        /// <summary>
        /// The absolute deadline assigned to this turn.<br/>
        /// Example: {"deadline":"2026-12-13T12:00:00Z","id":"rd_123","reason":"activated","type":"reasoning_deadline"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ReasoningDeadlineItem? ReasoningDeadline { get; init; }
#else
        public global::OpenRouter.ReasoningDeadlineItem? ReasoningDeadline { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ReasoningDeadline))]
#endif
        public bool IsReasoningDeadline => ReasoningDeadline != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickReasoningDeadline(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ReasoningDeadlineItem? value)
        {
            value = ReasoningDeadline;
            return IsReasoningDeadline;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ReasoningDeadlineItem PickReasoningDeadline() => ReasoningDeadline is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ReasoningDeadline' but the value was {ToString()}.");

        /// <summary>
        /// A timestamp supplied to the model while reasoning.<br/>
        /// Example: {"current_time":"2026-12-13T12:00:00Z","id":"ctr_123","type":"current_time_reminder"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.CurrentTimeReminderItem? CurrentTimeReminder { get; init; }
#else
        public global::OpenRouter.CurrentTimeReminderItem? CurrentTimeReminder { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CurrentTimeReminder))]
#endif
        public bool IsCurrentTimeReminder => CurrentTimeReminder != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCurrentTimeReminder(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.CurrentTimeReminderItem? value)
        {
            value = CurrentTimeReminder;
            return IsCurrentTimeReminder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.CurrentTimeReminderItem PickCurrentTimeReminder() => CurrentTimeReminder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CurrentTimeReminder' but the value was {ToString()}.");

        /// <summary>
        /// A call to the provider-hosted clock.<br/>
        /// Example: {"call_id":"call_123","id":"cc_123","type":"clock_call"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ClockCallItem? ClockCall { get; init; }
#else
        public global::OpenRouter.ClockCallItem? ClockCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ClockCall))]
#endif
        public bool IsClockCall => ClockCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickClockCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ClockCallItem? value)
        {
            value = ClockCall;
            return IsClockCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ClockCallItem PickClockCall() => ClockCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ClockCall' but the value was {ToString()}.");

        /// <summary>
        /// The timestamp returned by the provider-hosted clock.<br/>
        /// Example: {"call_id":"call_123","id":"cco_123","output":"2026-12-13T12:00:00Z","type":"clock_call_output"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ClockCallOutputItem? ClockCallOutput { get; init; }
#else
        public global::OpenRouter.ClockCallOutputItem? ClockCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ClockCallOutput))]
#endif
        public bool IsClockCallOutput => ClockCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickClockCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ClockCallOutputItem? value)
        {
            value = ClockCallOutput;
            return IsClockCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ClockCallOutputItem PickClockCallOutput() => ClockCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ClockCallOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemMcpListTools? McpListTools { get; init; }
#else
        public global::OpenRouter.OutputItemMcpListTools? McpListTools { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpListTools))]
#endif
        public bool IsMcpListTools => McpListTools != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpListTools(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemMcpListTools? value)
        {
            value = McpListTools;
            return IsMcpListTools;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemMcpListTools PickMcpListTools() => McpListTools is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpListTools' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemMcpCall? McpCall { get; init; }
#else
        public global::OpenRouter.OutputItemMcpCall? McpCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpCall))]
#endif
        public bool IsMcpCall => McpCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemMcpCall? value)
        {
            value = McpCall;
            return IsMcpCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemMcpCall PickMcpCall() => McpCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemMcpApprovalRequest? McpApprovalRequest { get; init; }
#else
        public global::OpenRouter.OutputItemMcpApprovalRequest? McpApprovalRequest { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpApprovalRequest))]
#endif
        public bool IsMcpApprovalRequest => McpApprovalRequest != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpApprovalRequest(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemMcpApprovalRequest? value)
        {
            value = McpApprovalRequest;
            return IsMcpApprovalRequest;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemMcpApprovalRequest PickMcpApprovalRequest() => McpApprovalRequest is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpApprovalRequest' but the value was {ToString()}.");

        /// <summary>
        /// A native client-executed tool_search_call item returned by OpenAI Responses<br/>
        /// Example: {"arguments":{"query":"weather"},"call_id":"call_search_1","execution":"client","status":"completed","type":"tool_search_call"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemToolSearchCall? ToolSearchCall { get; init; }
#else
        public global::OpenRouter.OutputItemToolSearchCall? ToolSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolSearchCall))]
#endif
        public bool IsToolSearchCall => ToolSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemToolSearchCall? value)
        {
            value = ToolSearchCall;
            return IsToolSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemToolSearchCall PickToolSearchCall() => ToolSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchCall' but the value was {ToString()}.");

        /// <summary>
        /// The model asks your app for the metadata of a video. Answer with a `video_metadata_call_output`.<br/>
        /// Example: {"call_id":"call_meta","execution":"client","id":"vmc_123","type":"video_metadata_call","video_id":"checkout"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemVideoMetadataCall? VideoMetadataCall { get; init; }
#else
        public global::OpenRouter.OutputItemVideoMetadataCall? VideoMetadataCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoMetadataCall))]
#endif
        public bool IsVideoMetadataCall => VideoMetadataCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoMetadataCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemVideoMetadataCall? value)
        {
            value = VideoMetadataCall;
            return IsVideoMetadataCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemVideoMetadataCall PickVideoMetadataCall() => VideoMetadataCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoMetadataCall' but the value was {ToString()}.");

        /// <summary>
        /// The model asks your app for frames or audio from a video. Answer with a `video_read_call_output`, and replay this item unchanged.<br/>
        /// Example: {"call_id":"call_123","compression":0.05,"end_seconds":3,"execution":"client","frames":{"fps":2,"size":{"height":432,"width":768}},"id":"vrc_123","modalities":["frames","audio"],"start_seconds":1,"status":"completed","type":"video_read_call","video_id":"checkout"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.OutputItemVideoReadCall? VideoReadCall { get; init; }
#else
        public global::OpenRouter.OutputItemVideoReadCall? VideoReadCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoReadCall))]
#endif
        public bool IsVideoReadCall => VideoReadCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoReadCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.OutputItemVideoReadCall? value)
        {
            value = VideoReadCall;
            return IsVideoReadCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.OutputItemVideoReadCall PickVideoReadCall() => VideoReadCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReadCall' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputMessage value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputMessage?(AlignmentResponsesRejectedItem @this) => @this.Message;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputMessage? value)
        {
            Message = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromMessage(global::OpenRouter.OutputMessage? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemReasoning value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemReasoning?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemReasoning?(AlignmentResponsesRejectedItem @this) => @this.Reasoning;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemReasoning? value)
        {
            Reasoning = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromReasoning(global::OpenRouter.OutputItemReasoning? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemFunctionCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemFunctionCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemFunctionCall?(AlignmentResponsesRejectedItem @this) => @this.FunctionCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemFunctionCall? value)
        {
            FunctionCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromFunctionCall(global::OpenRouter.OutputItemFunctionCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemCustomToolCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemCustomToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemCustomToolCall?(AlignmentResponsesRejectedItem @this) => @this.CustomToolCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemCustomToolCall? value)
        {
            CustomToolCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromCustomToolCall(global::OpenRouter.OutputItemCustomToolCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemWebSearchCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemWebSearchCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemWebSearchCall?(AlignmentResponsesRejectedItem @this) => @this.WebSearchCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemWebSearchCall? value)
        {
            WebSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromWebSearchCall(global::OpenRouter.OutputItemWebSearchCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemFileSearchCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemFileSearchCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemFileSearchCall?(AlignmentResponsesRejectedItem @this) => @this.FileSearchCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemFileSearchCall? value)
        {
            FileSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromFileSearchCall(global::OpenRouter.OutputItemFileSearchCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemImageGenerationCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemImageGenerationCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemImageGenerationCall?(AlignmentResponsesRejectedItem @this) => @this.ImageGenerationCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemImageGenerationCall? value)
        {
            ImageGenerationCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromImageGenerationCall(global::OpenRouter.OutputItemImageGenerationCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemApplyPatchCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemApplyPatchCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemApplyPatchCall?(AlignmentResponsesRejectedItem @this) => @this.ApplyPatchCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemApplyPatchCall? value)
        {
            ApplyPatchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromApplyPatchCall(global::OpenRouter.OutputItemApplyPatchCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemCodeInterpreterCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemCodeInterpreterCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemCodeInterpreterCall?(AlignmentResponsesRejectedItem @this) => @this.CodeInterpreterCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemCodeInterpreterCall? value)
        {
            CodeInterpreterCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromCodeInterpreterCall(global::OpenRouter.OutputItemCodeInterpreterCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemCompaction value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemCompaction?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemCompaction?(AlignmentResponsesRejectedItem @this) => @this.Compaction;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemCompaction? value)
        {
            Compaction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromCompaction(global::OpenRouter.OutputItemCompaction? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.ReasoningDeadlineItem value) => new AlignmentResponsesRejectedItem((global::OpenRouter.ReasoningDeadlineItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ReasoningDeadlineItem?(AlignmentResponsesRejectedItem @this) => @this.ReasoningDeadline;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.ReasoningDeadlineItem? value)
        {
            ReasoningDeadline = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromReasoningDeadline(global::OpenRouter.ReasoningDeadlineItem? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.CurrentTimeReminderItem value) => new AlignmentResponsesRejectedItem((global::OpenRouter.CurrentTimeReminderItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.CurrentTimeReminderItem?(AlignmentResponsesRejectedItem @this) => @this.CurrentTimeReminder;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.CurrentTimeReminderItem? value)
        {
            CurrentTimeReminder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromCurrentTimeReminder(global::OpenRouter.CurrentTimeReminderItem? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.ClockCallItem value) => new AlignmentResponsesRejectedItem((global::OpenRouter.ClockCallItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ClockCallItem?(AlignmentResponsesRejectedItem @this) => @this.ClockCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.ClockCallItem? value)
        {
            ClockCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromClockCall(global::OpenRouter.ClockCallItem? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.ClockCallOutputItem value) => new AlignmentResponsesRejectedItem((global::OpenRouter.ClockCallOutputItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ClockCallOutputItem?(AlignmentResponsesRejectedItem @this) => @this.ClockCallOutput;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.ClockCallOutputItem? value)
        {
            ClockCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromClockCallOutput(global::OpenRouter.ClockCallOutputItem? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemMcpListTools value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemMcpListTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemMcpListTools?(AlignmentResponsesRejectedItem @this) => @this.McpListTools;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemMcpListTools? value)
        {
            McpListTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromMcpListTools(global::OpenRouter.OutputItemMcpListTools? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemMcpCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemMcpCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemMcpCall?(AlignmentResponsesRejectedItem @this) => @this.McpCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemMcpCall? value)
        {
            McpCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromMcpCall(global::OpenRouter.OutputItemMcpCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemMcpApprovalRequest value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemMcpApprovalRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemMcpApprovalRequest?(AlignmentResponsesRejectedItem @this) => @this.McpApprovalRequest;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemMcpApprovalRequest? value)
        {
            McpApprovalRequest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromMcpApprovalRequest(global::OpenRouter.OutputItemMcpApprovalRequest? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemToolSearchCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemToolSearchCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemToolSearchCall?(AlignmentResponsesRejectedItem @this) => @this.ToolSearchCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemToolSearchCall? value)
        {
            ToolSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromToolSearchCall(global::OpenRouter.OutputItemToolSearchCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemVideoMetadataCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemVideoMetadataCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemVideoMetadataCall?(AlignmentResponsesRejectedItem @this) => @this.VideoMetadataCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemVideoMetadataCall? value)
        {
            VideoMetadataCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromVideoMetadataCall(global::OpenRouter.OutputItemVideoMetadataCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemVideoReadCall value) => new AlignmentResponsesRejectedItem((global::OpenRouter.OutputItemVideoReadCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.OutputItemVideoReadCall?(AlignmentResponsesRejectedItem @this) => @this.VideoReadCall;

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(global::OpenRouter.OutputItemVideoReadCall? value)
        {
            VideoReadCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AlignmentResponsesRejectedItem FromVideoReadCall(global::OpenRouter.OutputItemVideoReadCall? value) => new AlignmentResponsesRejectedItem(value);

        /// <summary>
        ///
        /// </summary>
        public AlignmentResponsesRejectedItem(
            global::OpenRouter.AlignmentResponsesRejectedItemDiscriminatorType? type,
            global::OpenRouter.OutputMessage? message,
            global::OpenRouter.OutputItemReasoning? reasoning,
            global::OpenRouter.OutputItemFunctionCall? functionCall,
            global::OpenRouter.OutputItemCustomToolCall? customToolCall,
            global::OpenRouter.OutputItemWebSearchCall? webSearchCall,
            global::OpenRouter.OutputItemFileSearchCall? fileSearchCall,
            global::OpenRouter.OutputItemImageGenerationCall? imageGenerationCall,
            global::OpenRouter.OutputItemApplyPatchCall? applyPatchCall,
            global::OpenRouter.OutputItemCodeInterpreterCall? codeInterpreterCall,
            global::OpenRouter.OutputItemCompaction? compaction,
            global::OpenRouter.ReasoningDeadlineItem? reasoningDeadline,
            global::OpenRouter.CurrentTimeReminderItem? currentTimeReminder,
            global::OpenRouter.ClockCallItem? clockCall,
            global::OpenRouter.ClockCallOutputItem? clockCallOutput,
            global::OpenRouter.OutputItemMcpListTools? mcpListTools,
            global::OpenRouter.OutputItemMcpCall? mcpCall,
            global::OpenRouter.OutputItemMcpApprovalRequest? mcpApprovalRequest,
            global::OpenRouter.OutputItemToolSearchCall? toolSearchCall,
            global::OpenRouter.OutputItemVideoMetadataCall? videoMetadataCall,
            global::OpenRouter.OutputItemVideoReadCall? videoReadCall
            )
        {
            Type = type;

            Message = message;
            Reasoning = reasoning;
            FunctionCall = functionCall;
            CustomToolCall = customToolCall;
            WebSearchCall = webSearchCall;
            FileSearchCall = fileSearchCall;
            ImageGenerationCall = imageGenerationCall;
            ApplyPatchCall = applyPatchCall;
            CodeInterpreterCall = codeInterpreterCall;
            Compaction = compaction;
            ReasoningDeadline = reasoningDeadline;
            CurrentTimeReminder = currentTimeReminder;
            ClockCall = clockCall;
            ClockCallOutput = clockCallOutput;
            McpListTools = mcpListTools;
            McpCall = mcpCall;
            McpApprovalRequest = mcpApprovalRequest;
            ToolSearchCall = toolSearchCall;
            VideoMetadataCall = videoMetadataCall;
            VideoReadCall = videoReadCall;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            VideoReadCall as object ??
            VideoMetadataCall as object ??
            ToolSearchCall as object ??
            McpApprovalRequest as object ??
            McpCall as object ??
            McpListTools as object ??
            ClockCallOutput as object ??
            ClockCall as object ??
            CurrentTimeReminder as object ??
            ReasoningDeadline as object ??
            Compaction as object ??
            CodeInterpreterCall as object ??
            ApplyPatchCall as object ??
            ImageGenerationCall as object ??
            FileSearchCall as object ??
            WebSearchCall as object ??
            CustomToolCall as object ??
            FunctionCall as object ??
            Reasoning as object ??
            Message as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Message?.ToString() ??
            Reasoning?.ToString() ??
            FunctionCall?.ToString() ??
            CustomToolCall?.ToString() ??
            WebSearchCall?.ToString() ??
            FileSearchCall?.ToString() ??
            ImageGenerationCall?.ToString() ??
            ApplyPatchCall?.ToString() ??
            CodeInterpreterCall?.ToString() ??
            Compaction?.ToString() ??
            ReasoningDeadline?.ToString() ??
            CurrentTimeReminder?.ToString() ??
            ClockCall?.ToString() ??
            ClockCallOutput?.ToString() ??
            McpListTools?.ToString() ??
            McpCall?.ToString() ??
            McpApprovalRequest?.ToString() ??
            ToolSearchCall?.ToString() ??
            VideoMetadataCall?.ToString() ??
            VideoReadCall?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && IsToolSearchCall && !IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && IsVideoMetadataCall && !IsVideoReadCall || !IsMessage && !IsReasoning && !IsFunctionCall && !IsCustomToolCall && !IsWebSearchCall && !IsFileSearchCall && !IsImageGenerationCall && !IsApplyPatchCall && !IsCodeInterpreterCall && !IsCompaction && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsMcpListTools && !IsMcpCall && !IsMcpApprovalRequest && !IsToolSearchCall && !IsVideoMetadataCall && IsVideoReadCall;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.OutputMessage, TResult>? message = null,
            global::System.Func<global::OpenRouter.OutputItemReasoning, TResult>? reasoning = null,
            global::System.Func<global::OpenRouter.OutputItemFunctionCall, TResult>? functionCall = null,
            global::System.Func<global::OpenRouter.OutputItemCustomToolCall, TResult>? customToolCall = null,
            global::System.Func<global::OpenRouter.OutputItemWebSearchCall, TResult>? webSearchCall = null,
            global::System.Func<global::OpenRouter.OutputItemFileSearchCall, TResult>? fileSearchCall = null,
            global::System.Func<global::OpenRouter.OutputItemImageGenerationCall, TResult>? imageGenerationCall = null,
            global::System.Func<global::OpenRouter.OutputItemApplyPatchCall, TResult>? applyPatchCall = null,
            global::System.Func<global::OpenRouter.OutputItemCodeInterpreterCall, TResult>? codeInterpreterCall = null,
            global::System.Func<global::OpenRouter.OutputItemCompaction, TResult>? compaction = null,
            global::System.Func<global::OpenRouter.ReasoningDeadlineItem, TResult>? reasoningDeadline = null,
            global::System.Func<global::OpenRouter.CurrentTimeReminderItem, TResult>? currentTimeReminder = null,
            global::System.Func<global::OpenRouter.ClockCallItem, TResult>? clockCall = null,
            global::System.Func<global::OpenRouter.ClockCallOutputItem, TResult>? clockCallOutput = null,
            global::System.Func<global::OpenRouter.OutputItemMcpListTools, TResult>? mcpListTools = null,
            global::System.Func<global::OpenRouter.OutputItemMcpCall, TResult>? mcpCall = null,
            global::System.Func<global::OpenRouter.OutputItemMcpApprovalRequest, TResult>? mcpApprovalRequest = null,
            global::System.Func<global::OpenRouter.OutputItemToolSearchCall, TResult>? toolSearchCall = null,
            global::System.Func<global::OpenRouter.OutputItemVideoMetadataCall, TResult>? videoMetadataCall = null,
            global::System.Func<global::OpenRouter.OutputItemVideoReadCall, TResult>? videoReadCall = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0 && message != null)
            {
                return message(__value0);
            }
            else if (Reasoning is { } __value1 && reasoning != null)
            {
                return reasoning(__value1);
            }
            else if (FunctionCall is { } __value2 && functionCall != null)
            {
                return functionCall(__value2);
            }
            else if (CustomToolCall is { } __value3 && customToolCall != null)
            {
                return customToolCall(__value3);
            }
            else if (WebSearchCall is { } __value4 && webSearchCall != null)
            {
                return webSearchCall(__value4);
            }
            else if (FileSearchCall is { } __value5 && fileSearchCall != null)
            {
                return fileSearchCall(__value5);
            }
            else if (ImageGenerationCall is { } __value6 && imageGenerationCall != null)
            {
                return imageGenerationCall(__value6);
            }
            else if (ApplyPatchCall is { } __value7 && applyPatchCall != null)
            {
                return applyPatchCall(__value7);
            }
            else if (CodeInterpreterCall is { } __value8 && codeInterpreterCall != null)
            {
                return codeInterpreterCall(__value8);
            }
            else if (Compaction is { } __value9 && compaction != null)
            {
                return compaction(__value9);
            }
            else if (ReasoningDeadline is { } __value10 && reasoningDeadline != null)
            {
                return reasoningDeadline(__value10);
            }
            else if (CurrentTimeReminder is { } __value11 && currentTimeReminder != null)
            {
                return currentTimeReminder(__value11);
            }
            else if (ClockCall is { } __value12 && clockCall != null)
            {
                return clockCall(__value12);
            }
            else if (ClockCallOutput is { } __value13 && clockCallOutput != null)
            {
                return clockCallOutput(__value13);
            }
            else if (McpListTools is { } __value14 && mcpListTools != null)
            {
                return mcpListTools(__value14);
            }
            else if (McpCall is { } __value15 && mcpCall != null)
            {
                return mcpCall(__value15);
            }
            else if (McpApprovalRequest is { } __value16 && mcpApprovalRequest != null)
            {
                return mcpApprovalRequest(__value16);
            }
            else if (ToolSearchCall is { } __value17 && toolSearchCall != null)
            {
                return toolSearchCall(__value17);
            }
            else if (VideoMetadataCall is { } __value18 && videoMetadataCall != null)
            {
                return videoMetadataCall(__value18);
            }
            else if (VideoReadCall is { } __value19 && videoReadCall != null)
            {
                return videoReadCall(__value19);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.OutputMessage>? message = null,

            global::System.Action<global::OpenRouter.OutputItemReasoning>? reasoning = null,

            global::System.Action<global::OpenRouter.OutputItemFunctionCall>? functionCall = null,

            global::System.Action<global::OpenRouter.OutputItemCustomToolCall>? customToolCall = null,

            global::System.Action<global::OpenRouter.OutputItemWebSearchCall>? webSearchCall = null,

            global::System.Action<global::OpenRouter.OutputItemFileSearchCall>? fileSearchCall = null,

            global::System.Action<global::OpenRouter.OutputItemImageGenerationCall>? imageGenerationCall = null,

            global::System.Action<global::OpenRouter.OutputItemApplyPatchCall>? applyPatchCall = null,

            global::System.Action<global::OpenRouter.OutputItemCodeInterpreterCall>? codeInterpreterCall = null,

            global::System.Action<global::OpenRouter.OutputItemCompaction>? compaction = null,

            global::System.Action<global::OpenRouter.ReasoningDeadlineItem>? reasoningDeadline = null,

            global::System.Action<global::OpenRouter.CurrentTimeReminderItem>? currentTimeReminder = null,

            global::System.Action<global::OpenRouter.ClockCallItem>? clockCall = null,

            global::System.Action<global::OpenRouter.ClockCallOutputItem>? clockCallOutput = null,

            global::System.Action<global::OpenRouter.OutputItemMcpListTools>? mcpListTools = null,

            global::System.Action<global::OpenRouter.OutputItemMcpCall>? mcpCall = null,

            global::System.Action<global::OpenRouter.OutputItemMcpApprovalRequest>? mcpApprovalRequest = null,

            global::System.Action<global::OpenRouter.OutputItemToolSearchCall>? toolSearchCall = null,

            global::System.Action<global::OpenRouter.OutputItemVideoMetadataCall>? videoMetadataCall = null,

            global::System.Action<global::OpenRouter.OutputItemVideoReadCall>? videoReadCall = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0)
            {
                message?.Invoke(__value0);
            }
            else if (Reasoning is { } __value1)
            {
                reasoning?.Invoke(__value1);
            }
            else if (FunctionCall is { } __value2)
            {
                functionCall?.Invoke(__value2);
            }
            else if (CustomToolCall is { } __value3)
            {
                customToolCall?.Invoke(__value3);
            }
            else if (WebSearchCall is { } __value4)
            {
                webSearchCall?.Invoke(__value4);
            }
            else if (FileSearchCall is { } __value5)
            {
                fileSearchCall?.Invoke(__value5);
            }
            else if (ImageGenerationCall is { } __value6)
            {
                imageGenerationCall?.Invoke(__value6);
            }
            else if (ApplyPatchCall is { } __value7)
            {
                applyPatchCall?.Invoke(__value7);
            }
            else if (CodeInterpreterCall is { } __value8)
            {
                codeInterpreterCall?.Invoke(__value8);
            }
            else if (Compaction is { } __value9)
            {
                compaction?.Invoke(__value9);
            }
            else if (ReasoningDeadline is { } __value10)
            {
                reasoningDeadline?.Invoke(__value10);
            }
            else if (CurrentTimeReminder is { } __value11)
            {
                currentTimeReminder?.Invoke(__value11);
            }
            else if (ClockCall is { } __value12)
            {
                clockCall?.Invoke(__value12);
            }
            else if (ClockCallOutput is { } __value13)
            {
                clockCallOutput?.Invoke(__value13);
            }
            else if (McpListTools is { } __value14)
            {
                mcpListTools?.Invoke(__value14);
            }
            else if (McpCall is { } __value15)
            {
                mcpCall?.Invoke(__value15);
            }
            else if (McpApprovalRequest is { } __value16)
            {
                mcpApprovalRequest?.Invoke(__value16);
            }
            else if (ToolSearchCall is { } __value17)
            {
                toolSearchCall?.Invoke(__value17);
            }
            else if (VideoMetadataCall is { } __value18)
            {
                videoMetadataCall?.Invoke(__value18);
            }
            else if (VideoReadCall is { } __value19)
            {
                videoReadCall?.Invoke(__value19);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.OutputMessage>? message = null,
            global::System.Action<global::OpenRouter.OutputItemReasoning>? reasoning = null,
            global::System.Action<global::OpenRouter.OutputItemFunctionCall>? functionCall = null,
            global::System.Action<global::OpenRouter.OutputItemCustomToolCall>? customToolCall = null,
            global::System.Action<global::OpenRouter.OutputItemWebSearchCall>? webSearchCall = null,
            global::System.Action<global::OpenRouter.OutputItemFileSearchCall>? fileSearchCall = null,
            global::System.Action<global::OpenRouter.OutputItemImageGenerationCall>? imageGenerationCall = null,
            global::System.Action<global::OpenRouter.OutputItemApplyPatchCall>? applyPatchCall = null,
            global::System.Action<global::OpenRouter.OutputItemCodeInterpreterCall>? codeInterpreterCall = null,
            global::System.Action<global::OpenRouter.OutputItemCompaction>? compaction = null,
            global::System.Action<global::OpenRouter.ReasoningDeadlineItem>? reasoningDeadline = null,
            global::System.Action<global::OpenRouter.CurrentTimeReminderItem>? currentTimeReminder = null,
            global::System.Action<global::OpenRouter.ClockCallItem>? clockCall = null,
            global::System.Action<global::OpenRouter.ClockCallOutputItem>? clockCallOutput = null,
            global::System.Action<global::OpenRouter.OutputItemMcpListTools>? mcpListTools = null,
            global::System.Action<global::OpenRouter.OutputItemMcpCall>? mcpCall = null,
            global::System.Action<global::OpenRouter.OutputItemMcpApprovalRequest>? mcpApprovalRequest = null,
            global::System.Action<global::OpenRouter.OutputItemToolSearchCall>? toolSearchCall = null,
            global::System.Action<global::OpenRouter.OutputItemVideoMetadataCall>? videoMetadataCall = null,
            global::System.Action<global::OpenRouter.OutputItemVideoReadCall>? videoReadCall = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0)
            {
                message?.Invoke(__value0);
            }
            else if (Reasoning is { } __value1)
            {
                reasoning?.Invoke(__value1);
            }
            else if (FunctionCall is { } __value2)
            {
                functionCall?.Invoke(__value2);
            }
            else if (CustomToolCall is { } __value3)
            {
                customToolCall?.Invoke(__value3);
            }
            else if (WebSearchCall is { } __value4)
            {
                webSearchCall?.Invoke(__value4);
            }
            else if (FileSearchCall is { } __value5)
            {
                fileSearchCall?.Invoke(__value5);
            }
            else if (ImageGenerationCall is { } __value6)
            {
                imageGenerationCall?.Invoke(__value6);
            }
            else if (ApplyPatchCall is { } __value7)
            {
                applyPatchCall?.Invoke(__value7);
            }
            else if (CodeInterpreterCall is { } __value8)
            {
                codeInterpreterCall?.Invoke(__value8);
            }
            else if (Compaction is { } __value9)
            {
                compaction?.Invoke(__value9);
            }
            else if (ReasoningDeadline is { } __value10)
            {
                reasoningDeadline?.Invoke(__value10);
            }
            else if (CurrentTimeReminder is { } __value11)
            {
                currentTimeReminder?.Invoke(__value11);
            }
            else if (ClockCall is { } __value12)
            {
                clockCall?.Invoke(__value12);
            }
            else if (ClockCallOutput is { } __value13)
            {
                clockCallOutput?.Invoke(__value13);
            }
            else if (McpListTools is { } __value14)
            {
                mcpListTools?.Invoke(__value14);
            }
            else if (McpCall is { } __value15)
            {
                mcpCall?.Invoke(__value15);
            }
            else if (McpApprovalRequest is { } __value16)
            {
                mcpApprovalRequest?.Invoke(__value16);
            }
            else if (ToolSearchCall is { } __value17)
            {
                toolSearchCall?.Invoke(__value17);
            }
            else if (VideoMetadataCall is { } __value18)
            {
                videoMetadataCall?.Invoke(__value18);
            }
            else if (VideoReadCall is { } __value19)
            {
                videoReadCall?.Invoke(__value19);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Message,
                typeof(global::OpenRouter.OutputMessage),
                Reasoning,
                typeof(global::OpenRouter.OutputItemReasoning),
                FunctionCall,
                typeof(global::OpenRouter.OutputItemFunctionCall),
                CustomToolCall,
                typeof(global::OpenRouter.OutputItemCustomToolCall),
                WebSearchCall,
                typeof(global::OpenRouter.OutputItemWebSearchCall),
                FileSearchCall,
                typeof(global::OpenRouter.OutputItemFileSearchCall),
                ImageGenerationCall,
                typeof(global::OpenRouter.OutputItemImageGenerationCall),
                ApplyPatchCall,
                typeof(global::OpenRouter.OutputItemApplyPatchCall),
                CodeInterpreterCall,
                typeof(global::OpenRouter.OutputItemCodeInterpreterCall),
                Compaction,
                typeof(global::OpenRouter.OutputItemCompaction),
                ReasoningDeadline,
                typeof(global::OpenRouter.ReasoningDeadlineItem),
                CurrentTimeReminder,
                typeof(global::OpenRouter.CurrentTimeReminderItem),
                ClockCall,
                typeof(global::OpenRouter.ClockCallItem),
                ClockCallOutput,
                typeof(global::OpenRouter.ClockCallOutputItem),
                McpListTools,
                typeof(global::OpenRouter.OutputItemMcpListTools),
                McpCall,
                typeof(global::OpenRouter.OutputItemMcpCall),
                McpApprovalRequest,
                typeof(global::OpenRouter.OutputItemMcpApprovalRequest),
                ToolSearchCall,
                typeof(global::OpenRouter.OutputItemToolSearchCall),
                VideoMetadataCall,
                typeof(global::OpenRouter.OutputItemVideoMetadataCall),
                VideoReadCall,
                typeof(global::OpenRouter.OutputItemVideoReadCall),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(AlignmentResponsesRejectedItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputMessage?>.Default.Equals(Message, other.Message) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemReasoning?>.Default.Equals(Reasoning, other.Reasoning) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemFunctionCall?>.Default.Equals(FunctionCall, other.FunctionCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemCustomToolCall?>.Default.Equals(CustomToolCall, other.CustomToolCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemWebSearchCall?>.Default.Equals(WebSearchCall, other.WebSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemFileSearchCall?>.Default.Equals(FileSearchCall, other.FileSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemImageGenerationCall?>.Default.Equals(ImageGenerationCall, other.ImageGenerationCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemApplyPatchCall?>.Default.Equals(ApplyPatchCall, other.ApplyPatchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemCodeInterpreterCall?>.Default.Equals(CodeInterpreterCall, other.CodeInterpreterCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemCompaction?>.Default.Equals(Compaction, other.Compaction) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ReasoningDeadlineItem?>.Default.Equals(ReasoningDeadline, other.ReasoningDeadline) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.CurrentTimeReminderItem?>.Default.Equals(CurrentTimeReminder, other.CurrentTimeReminder) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ClockCallItem?>.Default.Equals(ClockCall, other.ClockCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ClockCallOutputItem?>.Default.Equals(ClockCallOutput, other.ClockCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemMcpListTools?>.Default.Equals(McpListTools, other.McpListTools) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemMcpCall?>.Default.Equals(McpCall, other.McpCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemMcpApprovalRequest?>.Default.Equals(McpApprovalRequest, other.McpApprovalRequest) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemToolSearchCall?>.Default.Equals(ToolSearchCall, other.ToolSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemVideoMetadataCall?>.Default.Equals(VideoMetadataCall, other.VideoMetadataCall) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.OutputItemVideoReadCall?>.Default.Equals(VideoReadCall, other.VideoReadCall)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AlignmentResponsesRejectedItem obj1, AlignmentResponsesRejectedItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AlignmentResponsesRejectedItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AlignmentResponsesRejectedItem obj1, AlignmentResponsesRejectedItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AlignmentResponsesRejectedItem o && Equals(o);
        }
    }
}
