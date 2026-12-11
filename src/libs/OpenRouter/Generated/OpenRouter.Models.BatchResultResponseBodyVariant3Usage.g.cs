
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchResultResponseBodyVariant3Usage
    {
        /// <summary>
        /// Example: {"ephemeral_1h_input_tokens":0,"ephemeral_5m_input_tokens":100}
        /// </summary>
        /// <example>{"ephemeral_1h_input_tokens":0,"ephemeral_5m_input_tokens":100}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_creation")]
        public global::OpenRouter.AnthropicCacheCreation? CacheCreation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_creation_input_tokens")]
        public int? CacheCreationInputTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_read_input_tokens")]
        public int? CacheReadInputTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost")]
        public double? Cost { get; set; }

        /// <summary>
        /// Breakdown of upstream inference costs<br/>
        /// Example: {"upstream_inference_completions_cost":0.0004,"upstream_inference_cost":null,"upstream_inference_prompt_cost":0.0008,"upstream_inference_request_cost":0.0005}
        /// </summary>
        /// <example>{"upstream_inference_completions_cost":0.0004,"upstream_inference_cost":null,"upstream_inference_prompt_cost":0.0008,"upstream_inference_request_cost":0.0005}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost_details")]
        public global::OpenRouter.CostDetails? CostDetails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deferred_tools_details")]
        public global::OpenRouter.BatchResultResponseBodyVariant3UsageDeferredToolsDetails? DeferredToolsDetails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inference_geo")]
        public string? InferenceGeo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_byok")]
        public bool? IsByok { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("iterations")]
        public global::System.Collections.Generic.IList<global::OpenRouter.AnthropicUsageIteration>? Iterations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int OutputTokens { get; set; }

        /// <summary>
        /// Example: {"thinking_tokens":0}
        /// </summary>
        /// <example>{"thinking_tokens":0}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens_details")]
        public global::OpenRouter.AnthropicOutputTokensDetails? OutputTokensDetails { get; set; }

        /// <summary>
        /// Example: {"tool_calls_executed":1,"tool_calls_requested":1,"web_fetch_requests":0,"web_search_requests":0}
        /// </summary>
        /// <example>{"tool_calls_executed":1,"tool_calls_requested":1,"web_fetch_requests":0,"web_search_requests":0}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("server_tool_use")]
        public global::OpenRouter.ORAnthropicServerToolUsage? ServerToolUse { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tier")]
        public string? ServiceTier { get; set; }

        /// <summary>
        /// Example: standard
        /// </summary>
        /// <example>standard</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnthropicSpeedJsonConverter))]
        public global::OpenRouter.AnthropicSpeed? Speed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant3Usage" /> class.
        /// </summary>
        /// <param name="inputTokens"></param>
        /// <param name="outputTokens"></param>
        /// <param name="cacheCreation">
        /// Example: {"ephemeral_1h_input_tokens":0,"ephemeral_5m_input_tokens":100}
        /// </param>
        /// <param name="cacheCreationInputTokens"></param>
        /// <param name="cacheReadInputTokens"></param>
        /// <param name="cost"></param>
        /// <param name="costDetails">
        /// Breakdown of upstream inference costs<br/>
        /// Example: {"upstream_inference_completions_cost":0.0004,"upstream_inference_cost":null,"upstream_inference_prompt_cost":0.0008,"upstream_inference_request_cost":0.0005}
        /// </param>
        /// <param name="deferredToolsDetails"></param>
        /// <param name="inferenceGeo"></param>
        /// <param name="isByok"></param>
        /// <param name="iterations"></param>
        /// <param name="outputTokensDetails">
        /// Example: {"thinking_tokens":0}
        /// </param>
        /// <param name="serverToolUse">
        /// Example: {"tool_calls_executed":1,"tool_calls_requested":1,"web_fetch_requests":0,"web_search_requests":0}
        /// </param>
        /// <param name="serviceTier"></param>
        /// <param name="speed">
        /// Example: standard
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchResultResponseBodyVariant3Usage(
            int inputTokens,
            int outputTokens,
            global::OpenRouter.AnthropicCacheCreation? cacheCreation,
            int? cacheCreationInputTokens,
            int? cacheReadInputTokens,
            double? cost,
            global::OpenRouter.CostDetails? costDetails,
            global::OpenRouter.BatchResultResponseBodyVariant3UsageDeferredToolsDetails? deferredToolsDetails,
            string? inferenceGeo,
            bool? isByok,
            global::System.Collections.Generic.IList<global::OpenRouter.AnthropicUsageIteration>? iterations,
            global::OpenRouter.AnthropicOutputTokensDetails? outputTokensDetails,
            global::OpenRouter.ORAnthropicServerToolUsage? serverToolUse,
            string? serviceTier,
            global::OpenRouter.AnthropicSpeed? speed)
        {
            this.CacheCreation = cacheCreation;
            this.CacheCreationInputTokens = cacheCreationInputTokens;
            this.CacheReadInputTokens = cacheReadInputTokens;
            this.Cost = cost;
            this.CostDetails = costDetails;
            this.DeferredToolsDetails = deferredToolsDetails;
            this.InferenceGeo = inferenceGeo;
            this.InputTokens = inputTokens;
            this.IsByok = isByok;
            this.Iterations = iterations;
            this.OutputTokens = outputTokens;
            this.OutputTokensDetails = outputTokensDetails;
            this.ServerToolUse = serverToolUse;
            this.ServiceTier = serviceTier;
            this.Speed = speed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant3Usage" /> class.
        /// </summary>
        public BatchResultResponseBodyVariant3Usage()
        {
        }

    }
}