
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Image generation result of a batch request: image links and when they expire
    /// </summary>
    public sealed partial class BatchImageGenerationResponse
    {
        /// <summary>
        /// Unix timestamp (seconds) when the image was generated<br/>
        /// Example: 1748372400
        /// </summary>
        /// <example>1748372400</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UnixTimestampJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTimeOffset Created { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.BatchImageGenerationImage> Data { get; set; }

        /// <summary>
        /// Unix timestamp (seconds) when the image URLs in `data` stop working. Download the images before then.<br/>
        /// Example: 1748458800
        /// </summary>
        /// <example>1748458800</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UnixTimestampJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTimeOffset ExpiresAt { get; set; }

        /// <summary>
        /// Generation ID of this request. Look up its cost and details with `GET /api/v1/generation?id=&lt;id&gt;`.<br/>
        /// Example: gen-batch-1748372400-3f1c9b2e7a5d4c8e0b61
        /// </summary>
        /// <example>gen-batch-1748372400-3f1c9b2e7a5d4c8e0b61</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Images the provider returned without usable image data. Present only when some images of the request are missing; `data` lists the rest.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("missing_images")]
        public global::System.Collections.Generic.IList<global::OpenRouter.BatchImageGenerationMissingImage>? MissingImages { get; set; }

        /// <summary>
        /// Token and cost usage for the image generation request, when available<br/>
        /// Example: {"completion_tokens":4175,"cost":0.04,"prompt_tokens":0,"total_tokens":4175}
        /// </summary>
        /// <example>{"completion_tokens":4175,"cost":0.04,"prompt_tokens":0,"total_tokens":4175}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::OpenRouter.ImageGenerationUsage? Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchImageGenerationResponse" /> class.
        /// </summary>
        /// <param name="created">
        /// Unix timestamp (seconds) when the image was generated<br/>
        /// Example: 1748372400
        /// </param>
        /// <param name="data"></param>
        /// <param name="expiresAt">
        /// Unix timestamp (seconds) when the image URLs in `data` stop working. Download the images before then.<br/>
        /// Example: 1748458800
        /// </param>
        /// <param name="id">
        /// Generation ID of this request. Look up its cost and details with `GET /api/v1/generation?id=&lt;id&gt;`.<br/>
        /// Example: gen-batch-1748372400-3f1c9b2e7a5d4c8e0b61
        /// </param>
        /// <param name="missingImages">
        /// Images the provider returned without usable image data. Present only when some images of the request are missing; `data` lists the rest.
        /// </param>
        /// <param name="usage">
        /// Token and cost usage for the image generation request, when available<br/>
        /// Example: {"completion_tokens":4175,"cost":0.04,"prompt_tokens":0,"total_tokens":4175}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchImageGenerationResponse(
            global::System.DateTimeOffset created,
            global::System.Collections.Generic.IList<global::OpenRouter.BatchImageGenerationImage> data,
            global::System.DateTimeOffset expiresAt,
            string? id,
            global::System.Collections.Generic.IList<global::OpenRouter.BatchImageGenerationMissingImage>? missingImages,
            global::OpenRouter.ImageGenerationUsage? usage)
        {
            this.Created = created;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.ExpiresAt = expiresAt;
            this.Id = id;
            this.MissingImages = missingImages;
            this.Usage = usage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchImageGenerationResponse" /> class.
        /// </summary>
        public BatchImageGenerationResponse()
        {
        }

    }
}