
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant2SupportedInputs
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail_levels")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsDetailLevels? DetailLevels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("formats")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsFormats? Formats { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_content_size_bytes")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxContentSizeBytes? MaxContentSizeBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("references")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsReferences? References { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsRole? Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sources")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsSources? Sources { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputs" /> class.
        /// </summary>
        /// <param name="detailLevels"></param>
        /// <param name="formats"></param>
        /// <param name="maxContentSizeBytes"></param>
        /// <param name="references"></param>
        /// <param name="role"></param>
        /// <param name="sources"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant2SupportedInputs(
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsDetailLevels? detailLevels,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsFormats? formats,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxContentSizeBytes? maxContentSizeBytes,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsReferences? references,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsRole? role,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsSources? sources)
        {
            this.DetailLevels = detailLevels;
            this.Formats = formats;
            this.MaxContentSizeBytes = maxContentSizeBytes;
            this.References = references;
            this.Role = role;
            this.Sources = sources;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant2SupportedInputs" /> class.
        /// </summary>
        public ModelInputModalityV2Variant2SupportedInputs()
        {
        }

    }
}