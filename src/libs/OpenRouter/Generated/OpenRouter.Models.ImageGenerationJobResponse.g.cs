
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// An asynchronous image generation job<br/>
    /// Example: {"generation_id":"gen-img-1789480874-Ab3dEf9hIjKlMnOpQrSt","id":"gen-img-1789480874-Ab3dEf9hIjKlMnOpQrSt","polling_url":"https://openrouter.ai/api/v1/images/jobs/gen-img-1789480874-Ab3dEf9hIjKlMnOpQrSt","status":"pending"}
    /// </summary>
    public sealed partial class ImageGenerationJobResponse
    {
        /// <summary>
        /// Why the job failed. Present once `status` is `failed`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// Unix timestamp in seconds of the earliest expiry among `urls`. Present once `status` is `completed`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UnixTimestampJsonConverter))]
        public global::System.DateTimeOffset? ExpiresAt { get; set; }

        /// <summary>
        /// The generation ID associated with this image generation job.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generation_id")]
        public string? GenerationId { get; set; }

        /// <summary>
        /// The image job ID, in the `gen-img-&lt;timestamp&gt;-&lt;20 alphanumerics&gt;` generation ID format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Absolute URL on the job’s OpenRouter regional host. Use it as returned to poll the job with your API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("polling_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PollingUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ImageGenerationJobResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ImageGenerationJobResponseStatus Status { get; set; }

        /// <summary>
        /// Signed download URLs for OpenRouter's stored copy of each output, in output order, usable without an API key until `expires_at`. Anyone holding a URL can download that output until it expires, so treat it like a secret. Present once `status` is `completed`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("urls")]
        public global::System.Collections.Generic.IList<string>? Urls { get; set; }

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
        /// Initializes a new instance of the <see cref="ImageGenerationJobResponse" /> class.
        /// </summary>
        /// <param name="id">
        /// The image job ID, in the `gen-img-&lt;timestamp&gt;-&lt;20 alphanumerics&gt;` generation ID format.
        /// </param>
        /// <param name="pollingUrl">
        /// Absolute URL on the job’s OpenRouter regional host. Use it as returned to poll the job with your API key.
        /// </param>
        /// <param name="status"></param>
        /// <param name="error">
        /// Why the job failed. Present once `status` is `failed`.
        /// </param>
        /// <param name="expiresAt">
        /// Unix timestamp in seconds of the earliest expiry among `urls`. Present once `status` is `completed`.
        /// </param>
        /// <param name="generationId">
        /// The generation ID associated with this image generation job.
        /// </param>
        /// <param name="urls">
        /// Signed download URLs for OpenRouter's stored copy of each output, in output order, usable without an API key until `expires_at`. Anyone holding a URL can download that output until it expires, so treat it like a secret. Present once `status` is `completed`.
        /// </param>
        /// <param name="usage">
        /// Token and cost usage for the image generation request, when available<br/>
        /// Example: {"completion_tokens":4175,"cost":0.04,"prompt_tokens":0,"total_tokens":4175}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageGenerationJobResponse(
            string id,
            string pollingUrl,
            global::OpenRouter.ImageGenerationJobResponseStatus status,
            string? error,
            global::System.DateTimeOffset? expiresAt,
            string? generationId,
            global::System.Collections.Generic.IList<string>? urls,
            global::OpenRouter.ImageGenerationUsage? usage)
        {
            this.Error = error;
            this.ExpiresAt = expiresAt;
            this.GenerationId = generationId;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.PollingUrl = pollingUrl ?? throw new global::System.ArgumentNullException(nameof(pollingUrl));
            this.Status = status;
            this.Urls = urls;
            this.Usage = usage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageGenerationJobResponse" /> class.
        /// </summary>
        public ImageGenerationJobResponse()
        {
        }

    }
}