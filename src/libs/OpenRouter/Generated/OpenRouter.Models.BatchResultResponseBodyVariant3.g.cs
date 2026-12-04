
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchResultResponseBodyVariant3
    {
        /// <summary>
        /// Example: {"expires_at":"2026-04-08T00:00:00Z","id":"ctr_01abc","skills":null}
        /// </summary>
        /// <example>{"expires_at":"2026-04-08T00:00:00Z","id":"ctr_01abc","skills":null}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("container")]
        public global::OpenRouter.AnthropicContainer? Container { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ORAnthropicContentBlock> Content { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context_management")]
        public global::OpenRouter.BatchResultResponseBodyVariant3ContextManagement? ContextManagement { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_transformations")]
        public global::System.Collections.Generic.IList<global::OpenRouter.AnthropicInputTransformation>? InputTransformations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Example: {"attempt":1,"endpoints":{"available":[{"model":"openai/gpt-4o","provider":"OpenAI","selected":true}],"total":1},"generation_time":2016,"is_byok":false,"region":"iad","requested":"openai/gpt-4o","strategy":"direct","summary":"available=1, selected=OpenAI"}
        /// </summary>
        /// <example>{"attempt":1,"endpoints":{"available":[{"model":"openai/gpt-4o","provider":"OpenAI","selected":true}],"total":1},"generation_time":2016,"is_byok":false,"region":"iad","requested":"openai/gpt-4o","strategy":"direct","summary":"available=1, selected=OpenAI"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("openrouter_metadata")]
        public global::OpenRouter.OpenRouterMetadata? OpenrouterMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.BatchResultResponseBodyVariant3RoleJsonConverter))]
        public global::OpenRouter.BatchResultResponseBodyVariant3Role Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safeguard_results")]
        public global::System.Collections.Generic.IList<global::OpenRouter.AnthropicSafeguardResult>? SafeguardResults { get; set; }

        /// <summary>
        /// Structured information about a refusal<br/>
        /// Example: {"category":"cyber","explanation":"The request was refused due to policy.","type":"refusal"}
        /// </summary>
        /// <example>{"category":"cyber","explanation":"The request was refused due to policy.","type":"refusal"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("stop_details")]
        public global::OpenRouter.AnthropicRefusalStopDetails? StopDetails { get; set; }

        /// <summary>
        /// Example: end_turn
        /// </summary>
        /// <example>end_turn</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("stop_reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ORAnthropicStopReasonJsonConverter))]
        public global::OpenRouter.ORAnthropicStopReason? StopReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stop_sequence")]
        public string? StopSequence { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.BatchResultResponseBodyVariant3TypeJsonConverter))]
        public global::OpenRouter.BatchResultResponseBodyVariant3Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.BatchResultResponseBodyVariant3Usage Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant3" /> class.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <param name="usage"></param>
        /// <param name="container">
        /// Example: {"expires_at":"2026-04-08T00:00:00Z","id":"ctr_01abc","skills":null}
        /// </param>
        /// <param name="contextManagement"></param>
        /// <param name="inputTransformations"></param>
        /// <param name="openrouterMetadata">
        /// Example: {"attempt":1,"endpoints":{"available":[{"model":"openai/gpt-4o","provider":"OpenAI","selected":true}],"total":1},"generation_time":2016,"is_byok":false,"region":"iad","requested":"openai/gpt-4o","strategy":"direct","summary":"available=1, selected=OpenAI"}
        /// </param>
        /// <param name="provider"></param>
        /// <param name="role"></param>
        /// <param name="safeguardResults"></param>
        /// <param name="stopDetails">
        /// Structured information about a refusal<br/>
        /// Example: {"category":"cyber","explanation":"The request was refused due to policy.","type":"refusal"}
        /// </param>
        /// <param name="stopReason">
        /// Example: end_turn
        /// </param>
        /// <param name="stopSequence"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchResultResponseBodyVariant3(
            global::System.Collections.Generic.IList<global::OpenRouter.ORAnthropicContentBlock> content,
            string id,
            string model,
            global::OpenRouter.BatchResultResponseBodyVariant3Usage usage,
            global::OpenRouter.AnthropicContainer? container,
            global::OpenRouter.BatchResultResponseBodyVariant3ContextManagement? contextManagement,
            global::System.Collections.Generic.IList<global::OpenRouter.AnthropicInputTransformation>? inputTransformations,
            global::OpenRouter.OpenRouterMetadata? openrouterMetadata,
            string? provider,
            global::OpenRouter.BatchResultResponseBodyVariant3Role role,
            global::System.Collections.Generic.IList<global::OpenRouter.AnthropicSafeguardResult>? safeguardResults,
            global::OpenRouter.AnthropicRefusalStopDetails? stopDetails,
            global::OpenRouter.ORAnthropicStopReason? stopReason,
            string? stopSequence,
            global::OpenRouter.BatchResultResponseBodyVariant3Type type)
        {
            this.Container = container;
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.ContextManagement = contextManagement;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.InputTransformations = inputTransformations;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.OpenrouterMetadata = openrouterMetadata;
            this.Provider = provider;
            this.Role = role;
            this.SafeguardResults = safeguardResults;
            this.StopDetails = stopDetails;
            this.StopReason = stopReason;
            this.StopSequence = stopSequence;
            this.Type = type;
            this.Usage = usage ?? throw new global::System.ArgumentNullException(nameof(usage));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant3" /> class.
        /// </summary>
        public BatchResultResponseBodyVariant3()
        {
        }

    }
}