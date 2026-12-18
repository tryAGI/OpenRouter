
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant6SupportedInputs
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assets")]
        public global::OpenRouter.ModelInputModalityV2Variant6SupportedInputsAssets? Assets { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("media_parts")]
        public global::OpenRouter.ModelInputModalityV2Variant6SupportedInputsMediaParts? MediaParts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        public global::OpenRouter.ModelInputModalityV2Variant6SupportedInputsState? State { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant6SupportedInputs" /> class.
        /// </summary>
        /// <param name="assets"></param>
        /// <param name="mediaParts"></param>
        /// <param name="state"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant6SupportedInputs(
            global::OpenRouter.ModelInputModalityV2Variant6SupportedInputsAssets? assets,
            global::OpenRouter.ModelInputModalityV2Variant6SupportedInputsMediaParts? mediaParts,
            global::OpenRouter.ModelInputModalityV2Variant6SupportedInputsState? state)
        {
            this.Assets = assets;
            this.MediaParts = mediaParts;
            this.State = state;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant6SupportedInputs" /> class.
        /// </summary>
        public ModelInputModalityV2Variant6SupportedInputs()
        {
        }

    }
}