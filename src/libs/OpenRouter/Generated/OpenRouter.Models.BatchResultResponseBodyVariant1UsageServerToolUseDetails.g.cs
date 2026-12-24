
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Usage for server-side tool execution (e.g., web search)
    /// </summary>
    public sealed partial class BatchResultResponseBodyVariant1UsageServerToolUseDetails
    {
        /// <summary>
        /// Number of OpenRouter server tool calls that executed and produced a result.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_calls_executed")]
        public int? ToolCallsExecuted { get; set; }

        /// <summary>
        /// Total number of OpenRouter server-orchestrated tool calls the model requested, across all tool types. Provider-native tools (e.g. native web search) are not counted here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_calls_requested")]
        public int? ToolCallsRequested { get; set; }

        /// <summary>
        /// Number of web fetches the provider ran with its native web fetch tool. Absent when no provider-native fetch count was reported; a fetch OpenRouter ran is counted in tool_calls_executed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("web_fetch_requests")]
        public int? WebFetchRequests { get; set; }

        /// <summary>
        /// Number of billed web searches run by server-side tools. A server-orchestrated search call that did not run (for example, refused by max_uses or the key spend limit) or that failed is not counted, so this can be lower than tool_calls_requested. For server-orchestrated tool calls a web search is also counted in tool_calls_requested; provider-native web search may report web_search_requests only. Do not sum the two.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("web_search_requests")]
        public int? WebSearchRequests { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant1UsageServerToolUseDetails" /> class.
        /// </summary>
        /// <param name="toolCallsExecuted">
        /// Number of OpenRouter server tool calls that executed and produced a result.
        /// </param>
        /// <param name="toolCallsRequested">
        /// Total number of OpenRouter server-orchestrated tool calls the model requested, across all tool types. Provider-native tools (e.g. native web search) are not counted here.
        /// </param>
        /// <param name="webFetchRequests">
        /// Number of web fetches the provider ran with its native web fetch tool. Absent when no provider-native fetch count was reported; a fetch OpenRouter ran is counted in tool_calls_executed.
        /// </param>
        /// <param name="webSearchRequests">
        /// Number of billed web searches run by server-side tools. A server-orchestrated search call that did not run (for example, refused by max_uses or the key spend limit) or that failed is not counted, so this can be lower than tool_calls_requested. For server-orchestrated tool calls a web search is also counted in tool_calls_requested; provider-native web search may report web_search_requests only. Do not sum the two.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchResultResponseBodyVariant1UsageServerToolUseDetails(
            int? toolCallsExecuted,
            int? toolCallsRequested,
            int? webFetchRequests,
            int? webSearchRequests)
        {
            this.ToolCallsExecuted = toolCallsExecuted;
            this.ToolCallsRequested = toolCallsRequested;
            this.WebFetchRequests = webFetchRequests;
            this.WebSearchRequests = webSearchRequests;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant1UsageServerToolUseDetails" /> class.
        /// </summary>
        public BatchResultResponseBodyVariant1UsageServerToolUseDetails()
        {
        }

    }
}