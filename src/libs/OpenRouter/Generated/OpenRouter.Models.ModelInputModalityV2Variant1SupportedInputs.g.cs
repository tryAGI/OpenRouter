
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant1SupportedInputs
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_context_length")]
        public global::OpenRouter.ModelInputModalityV2Variant1SupportedInputsMaxContextLength? MaxContextLength { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_prompt_length")]
        public global::OpenRouter.ModelInputModalityV2Variant1SupportedInputsMaxPromptLength? MaxPromptLength { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant1SupportedInputs" /> class.
        /// </summary>
        /// <param name="maxContextLength"></param>
        /// <param name="maxPromptLength"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant1SupportedInputs(
            global::OpenRouter.ModelInputModalityV2Variant1SupportedInputsMaxContextLength? maxContextLength,
            global::OpenRouter.ModelInputModalityV2Variant1SupportedInputsMaxPromptLength? maxPromptLength)
        {
            this.MaxContextLength = maxContextLength;
            this.MaxPromptLength = maxPromptLength;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant1SupportedInputs" /> class.
        /// </summary>
        public ModelInputModalityV2Variant1SupportedInputs()
        {
        }

    }
}