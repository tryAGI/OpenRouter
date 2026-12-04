
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// An image the provider returned that OpenRouter could not store. It is not billed.
    /// </summary>
    public sealed partial class BatchImageGenerationMissingImage
    {
        /// <summary>
        /// Position of the image among the images returned for this request, from 0<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Index { get; set; }

        /// <summary>
        /// Why the image is missing<br/>
        /// Example: The provider returned this image without readable image data.
        /// </summary>
        /// <example>The provider returned this image without readable image data.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchImageGenerationMissingImage" /> class.
        /// </summary>
        /// <param name="index">
        /// Position of the image among the images returned for this request, from 0<br/>
        /// Example: 1
        /// </param>
        /// <param name="message">
        /// Why the image is missing<br/>
        /// Example: The provider returned this image without readable image data.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchImageGenerationMissingImage(
            int index,
            string message)
        {
            this.Index = index;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchImageGenerationMissingImage" /> class.
        /// </summary>
        public BatchImageGenerationMissingImage()
        {
        }

    }
}