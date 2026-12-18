
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Zero Data Retention and training rules for requests made with this key. Null when the key cannot read guardrails: a Custom management key without the `guardrails:read` grant.<br/>
    /// Example: {"free_model_training_disabled":true,"paid_model_training_disabled":true,"zdr_required":{"anthropic":true,"google":true,"openai":true,"other":true,"xai":true}}
    /// </summary>
    public sealed partial class KeyDataPolicy
    {
        /// <summary>
        /// Whether this key's account settings or guardrails stop providers from training on prompts to free models.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("free_model_training_disabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool FreeModelTrainingDisabled { get; set; }

        /// <summary>
        /// Whether this key's account settings or guardrails stop providers from training on prompts to paid models.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("paid_model_training_disabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool PaidModelTrainingDisabled { get; set; }

        /// <summary>
        /// Whether this key's account settings or guardrails require Zero Data Retention for models from each lab.<br/>
        /// Example: {"anthropic":true,"google":true,"openai":true,"other":true,"xai":true}
        /// </summary>
        /// <example>{"anthropic":true,"google":true,"openai":true,"other":true,"xai":true}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("zdr_required")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.KeyDataPolicyZdrRequired ZdrRequired { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyDataPolicy" /> class.
        /// </summary>
        /// <param name="freeModelTrainingDisabled">
        /// Whether this key's account settings or guardrails stop providers from training on prompts to free models.<br/>
        /// Example: true
        /// </param>
        /// <param name="paidModelTrainingDisabled">
        /// Whether this key's account settings or guardrails stop providers from training on prompts to paid models.<br/>
        /// Example: true
        /// </param>
        /// <param name="zdrRequired">
        /// Whether this key's account settings or guardrails require Zero Data Retention for models from each lab.<br/>
        /// Example: {"anthropic":true,"google":true,"openai":true,"other":true,"xai":true}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KeyDataPolicy(
            bool freeModelTrainingDisabled,
            bool paidModelTrainingDisabled,
            global::OpenRouter.KeyDataPolicyZdrRequired zdrRequired)
        {
            this.FreeModelTrainingDisabled = freeModelTrainingDisabled;
            this.PaidModelTrainingDisabled = paidModelTrainingDisabled;
            this.ZdrRequired = zdrRequired ?? throw new global::System.ArgumentNullException(nameof(zdrRequired));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyDataPolicy" /> class.
        /// </summary>
        public KeyDataPolicy()
        {
        }

    }
}