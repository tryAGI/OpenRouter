
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelInputModalityV2Variant2SupportedInputs
    {
        /// <summary>
        /// Accepted width divided by height of each image, bounds included
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aspect_ratio")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsAspectRatio? AspectRatio { get; set; }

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
        /// Largest accepted size of each decoded image
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_content_size_bytes")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxContentSizeBytes? MaxContentSizeBytes { get; set; }

        /// <summary>
        /// Largest accepted pixel count (width x height) of each image
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_pixels")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxPixels? MaxPixels { get; set; }

        /// <summary>
        /// Largest accepted combined size of all decoded images in one request
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_total_content_size_bytes")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytes? MaxTotalContentSizeBytes { get; set; }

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
        /// Accepted width and height of each image; both sides must be in range
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("side_length")]
        public global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsSideLength? SideLength { get; set; }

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
        /// <param name="aspectRatio">
        /// Accepted width divided by height of each image, bounds included
        /// </param>
        /// <param name="detailLevels"></param>
        /// <param name="formats"></param>
        /// <param name="maxContentSizeBytes">
        /// Largest accepted size of each decoded image
        /// </param>
        /// <param name="maxPixels">
        /// Largest accepted pixel count (width x height) of each image
        /// </param>
        /// <param name="maxTotalContentSizeBytes">
        /// Largest accepted combined size of all decoded images in one request
        /// </param>
        /// <param name="references"></param>
        /// <param name="role"></param>
        /// <param name="sideLength">
        /// Accepted width and height of each image; both sides must be in range
        /// </param>
        /// <param name="sources"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelInputModalityV2Variant2SupportedInputs(
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsAspectRatio? aspectRatio,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsDetailLevels? detailLevels,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsFormats? formats,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxContentSizeBytes? maxContentSizeBytes,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxPixels? maxPixels,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsMaxTotalContentSizeBytes? maxTotalContentSizeBytes,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsReferences? references,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsRole? role,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsSideLength? sideLength,
            global::OpenRouter.ModelInputModalityV2Variant2SupportedInputsSources? sources)
        {
            this.AspectRatio = aspectRatio;
            this.DetailLevels = detailLevels;
            this.Formats = formats;
            this.MaxContentSizeBytes = maxContentSizeBytes;
            this.MaxPixels = maxPixels;
            this.MaxTotalContentSizeBytes = maxTotalContentSizeBytes;
            this.References = references;
            this.Role = role;
            this.SideLength = sideLength;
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