
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenResponsesResultVariant2
    {
        /// <summary>
        /// Access program the upstream provider reported for this response (OpenAI `access_programs`). `null` when the provider reported none, including OpenAI's implicit Standard program.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464<br/>
        /// Example: {"cyber":"standard"}
        /// </summary>
        /// <example>{"cyber":"standard"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_programs")]
        public global::OpenRouter.OpenResponsesResultVariant2AccessPrograms? AccessPrograms { get; set; }

        /// <summary>
        /// Beta. The result of the alignment plugin for this request; the shape may change.<br/>
        /// Example: {"calls":[{"call":1,"outcome":"allowed","rules":[{"applicable":true,"broken":false,"probability":0.04}]}]}
        /// </summary>
        /// <example>{"calls":[{"call":1,"outcome":"allowed","rules":[{"applicable":true,"broken":false,"probability":0.04}]}]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("alignment")]
        public global::OpenRouter.Alignment? Alignment { get; set; }

        /// <summary>
        /// Error of a failed response; `metadata` carries OpenRouter-specific details.<br/>
        /// Example: {"code":"server_error","message":"Alignment plugin: the reply could not be evaluated: evaluator_error","metadata":{"alignment":{"calls":[{"call":1,"outcome":"unavailable","reason":"evaluator_error"}]}}}
        /// </summary>
        /// <example>{"code":"server_error","message":"Alignment plugin: the reply could not be evaluated: evaluator_error","metadata":{"alignment":{"calls":[{"call":1,"outcome":"unavailable","reason":"evaluator_error"}]}}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public global::OpenRouter.OpenResponsesErrorField? Error { get; set; }

        /// <summary>
        /// Canonical OpenRouter error type, stable across all API formats<br/>
        /// Example: rate_limit_exceeded
        /// </summary>
        /// <example>rate_limit_exceeded</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ApiErrorTypeJsonConverter))]
        public global::OpenRouter.ApiErrorType? ErrorType { get; set; }

        /// <summary>
        /// Input items the upstream provider changed before inference (OpenAI `input_transformations`). Present only when the provider reported the field; empty when it changed nothing.<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_transformations")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ResponsesInputTransformation>? InputTransformations { get; set; }

        /// <summary>
        /// Example: {"attempt":1,"endpoints":{"available":[{"model":"openai/gpt-4o","provider":"OpenAI","selected":true}],"total":1},"generation_time":2016,"is_byok":false,"region":"iad","requested":"openai/gpt-4o","strategy":"direct","summary":"available=1, selected=OpenAI"}
        /// </summary>
        /// <example>{"attempt":1,"endpoints":{"available":[{"model":"openai/gpt-4o","provider":"OpenAI","selected":true}],"total":1},"generation_time":2016,"is_byok":false,"region":"iad","requested":"openai/gpt-4o","strategy":"direct","summary":"available=1, selected=OpenAI"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("openrouter_metadata")]
        public global::OpenRouter.OpenRouterMetadata? OpenrouterMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        public global::System.Collections.Generic.IList<global::OpenRouter.OutputItems>? Output { get; set; }

        /// <summary>
        /// The safeguard verdict for each client tool call of this response: OpenRouter Armor's, or the provider's own server-side safeguard results when it evaluated them. Present whenever a safeguard evaluated the response (even when nothing was flagged). Independent of the `openrouter_metadata` opt-in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safeguard_results")]
        public global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.AnthropicSafeguardResult, global::OpenRouter.ArmorSafeguardResult>>? SafeguardResults { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tier")]
        public string? ServiceTier { get; set; }

        /// <summary>
        /// Text output configuration including format and verbosity<br/>
        /// Example: {"format":{"type":"text"}}
        /// </summary>
        /// <example>{"format":{"type":"text"}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.TextExtendedConfigJsonConverter))]
        public global::OpenRouter.TextExtendedConfig? Text { get; set; }

        /// <summary>
        /// Token usage information for the response<br/>
        /// Example: {"cost":0.0012,"cost_details":{"upstream_inference_cost":null,"upstream_inference_input_cost":0.0008,"upstream_inference_output_cost":0.0004},"input_tokens":10,"input_tokens_details":{"cached_tokens":0},"output_tokens":25,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":35}
        /// </summary>
        /// <example>{"cost":0.0012,"cost_details":{"upstream_inference_cost":null,"upstream_inference_input_cost":0.0008,"upstream_inference_output_cost":0.0004},"input_tokens":10,"input_tokens_details":{"cached_tokens":0},"output_tokens":25,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":35}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::OpenRouter.AllOf<global::OpenRouter.OpenAIResponsesUsage, global::OpenRouter.UsageVariant12>? Usage { get; set; }

        /// <summary>
        /// Notices about how OpenRouter served the request, e.g. a 12h prompt cache setting that was not applied because the provider does not support 12h. Absent when there are none.<br/>
        /// Example: [The request asked for a 12h prompt cache, but Amazon Bedrock does not support that TTL; the 12h setting was not applied.]
        /// </summary>
        /// <example>[The request asked for a 12h prompt cache, but Amazon Bedrock does not support that TTL; the 12h setting was not applied.]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("warnings")]
        public global::System.Collections.Generic.IList<string>? Warnings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenResponsesResultVariant2" /> class.
        /// </summary>
        /// <param name="accessPrograms">
        /// Access program the upstream provider reported for this response (OpenAI `access_programs`). `null` when the provider reported none, including OpenAI's implicit Standard program.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464<br/>
        /// Example: {"cyber":"standard"}
        /// </param>
        /// <param name="alignment">
        /// Beta. The result of the alignment plugin for this request; the shape may change.<br/>
        /// Example: {"calls":[{"call":1,"outcome":"allowed","rules":[{"applicable":true,"broken":false,"probability":0.04}]}]}
        /// </param>
        /// <param name="error">
        /// Error of a failed response; `metadata` carries OpenRouter-specific details.<br/>
        /// Example: {"code":"server_error","message":"Alignment plugin: the reply could not be evaluated: evaluator_error","metadata":{"alignment":{"calls":[{"call":1,"outcome":"unavailable","reason":"evaluator_error"}]}}}
        /// </param>
        /// <param name="errorType">
        /// Canonical OpenRouter error type, stable across all API formats<br/>
        /// Example: rate_limit_exceeded
        /// </param>
        /// <param name="inputTransformations">
        /// Input items the upstream provider changed before inference (OpenAI `input_transformations`). Present only when the provider reported the field; empty when it changed nothing.<br/>
        /// Example: []
        /// </param>
        /// <param name="openrouterMetadata">
        /// Example: {"attempt":1,"endpoints":{"available":[{"model":"openai/gpt-4o","provider":"OpenAI","selected":true}],"total":1},"generation_time":2016,"is_byok":false,"region":"iad","requested":"openai/gpt-4o","strategy":"direct","summary":"available=1, selected=OpenAI"}
        /// </param>
        /// <param name="output"></param>
        /// <param name="safeguardResults">
        /// The safeguard verdict for each client tool call of this response: OpenRouter Armor's, or the provider's own server-side safeguard results when it evaluated them. Present whenever a safeguard evaluated the response (even when nothing was flagged). Independent of the `openrouter_metadata` opt-in.
        /// </param>
        /// <param name="serviceTier"></param>
        /// <param name="text">
        /// Text output configuration including format and verbosity<br/>
        /// Example: {"format":{"type":"text"}}
        /// </param>
        /// <param name="usage">
        /// Token usage information for the response<br/>
        /// Example: {"cost":0.0012,"cost_details":{"upstream_inference_cost":null,"upstream_inference_input_cost":0.0008,"upstream_inference_output_cost":0.0004},"input_tokens":10,"input_tokens_details":{"cached_tokens":0},"output_tokens":25,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":35}
        /// </param>
        /// <param name="warnings">
        /// Notices about how OpenRouter served the request, e.g. a 12h prompt cache setting that was not applied because the provider does not support 12h. Absent when there are none.<br/>
        /// Example: [The request asked for a 12h prompt cache, but Amazon Bedrock does not support that TTL; the 12h setting was not applied.]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenResponsesResultVariant2(
            global::OpenRouter.OpenResponsesResultVariant2AccessPrograms? accessPrograms,
            global::OpenRouter.Alignment? alignment,
            global::OpenRouter.OpenResponsesErrorField? error,
            global::OpenRouter.ApiErrorType? errorType,
            global::System.Collections.Generic.IList<global::OpenRouter.ResponsesInputTransformation>? inputTransformations,
            global::OpenRouter.OpenRouterMetadata? openrouterMetadata,
            global::System.Collections.Generic.IList<global::OpenRouter.OutputItems>? output,
            global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.AnthropicSafeguardResult, global::OpenRouter.ArmorSafeguardResult>>? safeguardResults,
            string? serviceTier,
            global::OpenRouter.TextExtendedConfig? text,
            global::OpenRouter.AllOf<global::OpenRouter.OpenAIResponsesUsage, global::OpenRouter.UsageVariant12>? usage,
            global::System.Collections.Generic.IList<string>? warnings)
        {
            this.AccessPrograms = accessPrograms;
            this.Alignment = alignment;
            this.Error = error;
            this.ErrorType = errorType;
            this.InputTransformations = inputTransformations;
            this.OpenrouterMetadata = openrouterMetadata;
            this.Output = output;
            this.SafeguardResults = safeguardResults;
            this.ServiceTier = serviceTier;
            this.Text = text;
            this.Usage = usage;
            this.Warnings = warnings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenResponsesResultVariant2" /> class.
        /// </summary>
        public OpenResponsesResultVariant2()
        {
        }

    }
}