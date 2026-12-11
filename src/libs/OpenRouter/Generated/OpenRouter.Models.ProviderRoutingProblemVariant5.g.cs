
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingProblemVariant5
    {
        /// <summary>
        /// An allowed model in the workspace guardrail has no per-model list and no matching entry in default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingProblemVariant5CodeJsonConverter))]
        public global::OpenRouter.ProviderRoutingProblemVariant5Code Code { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("list")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ProviderRoutingProblemVariant5List List { get; set; }

        /// <summary>
        /// Allowed model ID from the workspace guardrail<br/>
        /// Example: anthropic/claude-sonnet-4
        /// </summary>
        /// <example>anthropic/claude-sonnet-4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingProblemVariant5" /> class.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="model">
        /// Allowed model ID from the workspace guardrail<br/>
        /// Example: anthropic/claude-sonnet-4
        /// </param>
        /// <param name="code">
        /// An allowed model in the workspace guardrail has no per-model list and no matching entry in default.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingProblemVariant5(
            global::OpenRouter.ProviderRoutingProblemVariant5List list,
            string model,
            global::OpenRouter.ProviderRoutingProblemVariant5Code code)
        {
            this.Code = code;
            this.List = list ?? throw new global::System.ArgumentNullException(nameof(list));
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingProblemVariant5" /> class.
        /// </summary>
        public ProviderRoutingProblemVariant5()
        {
        }

    }
}