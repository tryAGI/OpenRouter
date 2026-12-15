
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionsV1ResponseUsage
    {
        /// <summary>
        /// What OpenRouter charges for the request, in credits. On a BYOK request this is the OpenRouter fee only.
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
        [global::System.Text.Json.Serialization.JsonPropertyName("image_tokens")]
        public int? ImageTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputTokens { get; set; }

        /// <summary>
        /// Of `input_tokens`, those the provider served from its prompt cache.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens_details")]
        public global::OpenRouter.DecisionsUsageInputTokensDetails? InputTokensDetails { get; set; }

        /// <summary>
        /// Whether a request was made using a Bring Your Own Key configuration
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_byok")]
        public bool? IsByok { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int OutputTokens { get; set; }

        /// <summary>
        /// Number of upstream passes when the fields did not fit in one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("passes")]
        public int? Passes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schema_tokens")]
        public int? SchemaTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state_tokens")]
        public int? StateTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1ResponseUsage" /> class.
        /// </summary>
        /// <param name="inputTokens"></param>
        /// <param name="outputTokens"></param>
        /// <param name="cost">
        /// What OpenRouter charges for the request, in credits. On a BYOK request this is the OpenRouter fee only.
        /// </param>
        /// <param name="costDetails">
        /// Breakdown of upstream inference costs<br/>
        /// Example: {"upstream_inference_completions_cost":0.0004,"upstream_inference_cost":null,"upstream_inference_prompt_cost":0.0008,"upstream_inference_request_cost":0.0005}
        /// </param>
        /// <param name="imageTokens"></param>
        /// <param name="inputTokensDetails">
        /// Of `input_tokens`, those the provider served from its prompt cache.
        /// </param>
        /// <param name="isByok">
        /// Whether a request was made using a Bring Your Own Key configuration
        /// </param>
        /// <param name="passes">
        /// Number of upstream passes when the fields did not fit in one.
        /// </param>
        /// <param name="schemaTokens"></param>
        /// <param name="stateTokens"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1ResponseUsage(
            int inputTokens,
            int outputTokens,
            double? cost,
            global::OpenRouter.CostDetails? costDetails,
            int? imageTokens,
            global::OpenRouter.DecisionsUsageInputTokensDetails? inputTokensDetails,
            bool? isByok,
            int? passes,
            int? schemaTokens,
            int? stateTokens)
        {
            this.Cost = cost;
            this.CostDetails = costDetails;
            this.ImageTokens = imageTokens;
            this.InputTokens = inputTokens;
            this.InputTokensDetails = inputTokensDetails;
            this.IsByok = isByok;
            this.OutputTokens = outputTokens;
            this.Passes = passes;
            this.SchemaTokens = schemaTokens;
            this.StateTokens = stateTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1ResponseUsage" /> class.
        /// </summary>
        public DecisionsV1ResponseUsage()
        {
        }

    }
}