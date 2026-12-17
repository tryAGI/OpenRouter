
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Image input content item. Provide either an image_url (a URL or a base64 data URL) or the file_id of an uploaded image. prompt_cache_breakpoint is forwarded only for image_url inputs; it is ignored when the image is sent by file_id.<br/>
    /// Example: {"detail":"auto","image_url":"https://example.com/image.jpg","type":"input_image"}
    /// </summary>
    public sealed partial class InputImage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.InputImageDetailJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.InputImageDetail Detail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_id")]
        public string? FileId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_url")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Marks an explicit prompt-cache boundary on this content block (OpenAI-style). Everything through the block carrying this marker is part of the candidate cached prefix. Supported natively by OpenAI GPT-5.6 and newer; on providers that use Anthropic-style `cache_control`, OpenRouter converts the marker to that format automatically. `ttl` ("30m" or "12h") overrides the request-level `prompt_cache_options.ttl` for this boundary; 12h writes bill at the higher cache-write rate.<br/>
        /// Example: {"mode":"explicit","ttl":"30m"}
        /// </summary>
        /// <example>{"mode":"explicit","ttl":"30m"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_breakpoint")]
        public global::OpenRouter.PromptCacheBreakpoint? PromptCacheBreakpoint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.InputImageTypeJsonConverter))]
        public global::OpenRouter.InputImageType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InputImage" /> class.
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="fileId"></param>
        /// <param name="imageUrl"></param>
        /// <param name="promptCacheBreakpoint">
        /// Marks an explicit prompt-cache boundary on this content block (OpenAI-style). Everything through the block carrying this marker is part of the candidate cached prefix. Supported natively by OpenAI GPT-5.6 and newer; on providers that use Anthropic-style `cache_control`, OpenRouter converts the marker to that format automatically. `ttl` ("30m" or "12h") overrides the request-level `prompt_cache_options.ttl` for this boundary; 12h writes bill at the higher cache-write rate.<br/>
        /// Example: {"mode":"explicit","ttl":"30m"}
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InputImage(
            global::OpenRouter.InputImageDetail detail,
            string? fileId,
            string? imageUrl,
            global::OpenRouter.PromptCacheBreakpoint? promptCacheBreakpoint,
            global::OpenRouter.InputImageType type)
        {
            this.Detail = detail;
            this.FileId = fileId;
            this.ImageUrl = imageUrl;
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InputImage" /> class.
        /// </summary>
        public InputImage()
        {
        }

    }
}