
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A native client-executed tool_search_call item returned by OpenAI Responses<br/>
    /// Example: {"arguments":{"query":"weather"},"call_id":"call_search_1","execution":"client","status":"completed","type":"tool_search_call"}
    /// </summary>
    public sealed partial class OutputItemToolSearchCall
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arguments")]
        public object? Arguments { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// Default Value: client
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.OutputItemToolSearchCallExecutionJsonConverter))]
        public global::OpenRouter.OutputItemToolSearchCallExecution? Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Default Value: completed
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.OutputItemToolSearchCallStatusJsonConverter))]
        public global::OpenRouter.OutputItemToolSearchCallStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.OutputItemToolSearchCallTypeJsonConverter))]
        public global::OpenRouter.OutputItemToolSearchCallType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OutputItemToolSearchCall" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="arguments"></param>
        /// <param name="execution">
        /// Default Value: client
        /// </param>
        /// <param name="id"></param>
        /// <param name="status">
        /// Default Value: completed
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OutputItemToolSearchCall(
            string callId,
            object? arguments,
            global::OpenRouter.OutputItemToolSearchCallExecution? execution,
            string? id,
            global::OpenRouter.OutputItemToolSearchCallStatus? status,
            global::OpenRouter.OutputItemToolSearchCallType type)
        {
            this.Arguments = arguments;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.Id = id;
            this.Status = status;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OutputItemToolSearchCall" /> class.
        /// </summary>
        public OutputItemToolSearchCall()
        {
        }

    }
}