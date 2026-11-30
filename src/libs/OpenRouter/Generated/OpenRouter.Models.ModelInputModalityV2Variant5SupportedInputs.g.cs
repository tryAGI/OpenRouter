
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant5SupportedInputs
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("formats")]
        public global::OpenRouter.ModelInputModalityV2Variant5SupportedInputsFormats? Formats { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_content_size_bytes")]
        public global::OpenRouter.ModelInputModalityV2Variant5SupportedInputsMaxContentSizeBytes? MaxContentSizeBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("references")]
        public global::OpenRouter.ModelInputModalityV2Variant5SupportedInputsReferences? References { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sources")]
        public global::OpenRouter.ModelInputModalityV2Variant5SupportedInputsSources? Sources { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant5SupportedInputs" /> class.
        /// </summary>
        /// <param name="formats"></param>
        /// <param name="maxContentSizeBytes"></param>
        /// <param name="references"></param>
        /// <param name="sources"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant5SupportedInputs(
            global::OpenRouter.ModelInputModalityV2Variant5SupportedInputsFormats? formats,
            global::OpenRouter.ModelInputModalityV2Variant5SupportedInputsMaxContentSizeBytes? maxContentSizeBytes,
            global::OpenRouter.ModelInputModalityV2Variant5SupportedInputsReferences? references,
            global::OpenRouter.ModelInputModalityV2Variant5SupportedInputsSources? sources)
        {
            this.Formats = formats;
            this.MaxContentSizeBytes = maxContentSizeBytes;
            this.References = references;
            this.Sources = sources;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant5SupportedInputs" /> class.
        /// </summary>
        public ModelInputModalityV2Variant5SupportedInputs()
        {
        }

    }
}