
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A generated image, as a link to its stored copy
    /// </summary>
    public sealed partial class BatchImageGenerationImage
    {
        /// <summary>
        /// Encrypted provider state for continuing an edit of this image, such as OpenAI gpt-image `encrypted_edit_state` or the Gemini image `thoughtSignature`. Pass the entries back unchanged as `image_edit_details`, together with this image in `input_references`, on a follow-up image-to-image request to the same provider. Present only when the provider returned it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_edit_details")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ImageEditDetail>? ImageEditDetails { get; set; }

        /// <summary>
        /// Layer metadata, present when the request asked the provider to split the image into layers (Seedream: `provider.options.seed.layer_decomposition: true` with the required `layer_decomposition_options.max_images`, 2 to 16). Decomposition requires `n` to be 1 or omitted; the response returns up to `max_images` images (the base image plus its layers).<br/>
        /// Example: {"background":"transparent","bounding_box":{"absolute":[238,124,786,673],"normalized":[232,121,768,657]},"description":"A solid red circle","name":"Red circle","z_index":1}
        /// </summary>
        /// <example>{"background":"transparent","bounding_box":{"absolute":[238,124,786,673],"normalized":[232,121,768,657]},"description":"A solid red circle","name":"Red circle","z_index":1}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("layer")]
        public global::OpenRouter.ImageGenerationLayer? Layer { get; set; }

        /// <summary>
        /// Media type (MIME type) of the image, e.g. `image/png`, `image/jpeg`, `image/webp`, `image/svg+xml`. May be omitted if the format could not be determined.<br/>
        /// Example: image/png
        /// </summary>
        /// <example>image/png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("media_type")]
        public string? MediaType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchImageGenerationImage" /> class.
        /// </summary>
        /// <param name="url"></param>
        /// <param name="imageEditDetails">
        /// Encrypted provider state for continuing an edit of this image, such as OpenAI gpt-image `encrypted_edit_state` or the Gemini image `thoughtSignature`. Pass the entries back unchanged as `image_edit_details`, together with this image in `input_references`, on a follow-up image-to-image request to the same provider. Present only when the provider returned it.
        /// </param>
        /// <param name="layer">
        /// Layer metadata, present when the request asked the provider to split the image into layers (Seedream: `provider.options.seed.layer_decomposition: true` with the required `layer_decomposition_options.max_images`, 2 to 16). Decomposition requires `n` to be 1 or omitted; the response returns up to `max_images` images (the base image plus its layers).<br/>
        /// Example: {"background":"transparent","bounding_box":{"absolute":[238,124,786,673],"normalized":[232,121,768,657]},"description":"A solid red circle","name":"Red circle","z_index":1}
        /// </param>
        /// <param name="mediaType">
        /// Media type (MIME type) of the image, e.g. `image/png`, `image/jpeg`, `image/webp`, `image/svg+xml`. May be omitted if the format could not be determined.<br/>
        /// Example: image/png
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchImageGenerationImage(
            string url,
            global::System.Collections.Generic.IList<global::OpenRouter.ImageEditDetail>? imageEditDetails,
            global::OpenRouter.ImageGenerationLayer? layer,
            string? mediaType)
        {
            this.ImageEditDetails = imageEditDetails;
            this.Layer = layer;
            this.MediaType = mediaType;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchImageGenerationImage" /> class.
        /// </summary>
        public BatchImageGenerationImage()
        {
        }

    }
}