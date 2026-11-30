
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant4SupportedInputs
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("formats")]
        public global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsFormats? Formats { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_content_size_bytes")]
        public global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytes? MaxContentSizeBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_seconds")]
        public global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxDurationSeconds? MaxDurationSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sources")]
        public global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsSources? Sources { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant4SupportedInputs" /> class.
        /// </summary>
        /// <param name="formats"></param>
        /// <param name="maxContentSizeBytes"></param>
        /// <param name="maxDurationSeconds"></param>
        /// <param name="sources"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant4SupportedInputs(
            global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsFormats? formats,
            global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytes? maxContentSizeBytes,
            global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxDurationSeconds? maxDurationSeconds,
            global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsSources? sources)
        {
            this.Formats = formats;
            this.MaxContentSizeBytes = maxContentSizeBytes;
            this.MaxDurationSeconds = maxDurationSeconds;
            this.Sources = sources;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInputModalityV2Variant4SupportedInputs" /> class.
        /// </summary>
        public ModelInputModalityV2Variant4SupportedInputs()
        {
        }

    }
}