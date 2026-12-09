
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// An asynchronous speech generation job<br/>
    /// Example: {"generation_id":"gen-tts-1789480874-Ab3dEf9hIjKlMnOpQrSt","id":"gen-tts-1789480874-Ab3dEf9hIjKlMnOpQrSt","polling_url":"https://openrouter.ai/api/v1/audio/speech/jobs/gen-tts-1789480874-Ab3dEf9hIjKlMnOpQrSt","status":"pending"}
    /// </summary>
    public sealed partial class SpeechGenerationJobResponse
    {
        /// <summary>
        /// Why the job failed. Present once `status` is `failed`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// Unix timestamp in seconds when `url` expires. Present alongside `url` once `status` is `completed` for callers authorized to read the job’s audio content.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UnixTimestampJsonConverter))]
        public global::System.DateTimeOffset? ExpiresAt { get; set; }

        /// <summary>
        /// The generation ID of the speech request the job runs; the same value as `id`. Look up its cost with `GET /generation`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generation_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GenerationId { get; set; }

        /// <summary>
        /// The speech job ID, in the `gen-tts-&lt;timestamp&gt;-&lt;20 alphanumerics&gt;` generation ID format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// MIME type of the generated audio (for example `audio/mpeg`). Present once `status` is `completed`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("media_type")]
        public string? MediaType { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.SpeechGenerationJobResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.SpeechGenerationJobResponseStatus Status { get; set; }

        /// <summary>
        /// Signed download URL for OpenRouter's stored copy of the audio, usable without an API key until `expires_at`. Anyone holding it can download the audio until it expires, so treat it like a secret. Present once `status` is `completed` for callers authorized to read the job's audio content; omitted for status-only callers such as management keys.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Usage and cost information for the speech generation. Present once `status` is `completed` when available.<br/>
        /// Example: {"cost":0.0005,"input_characters":38,"is_byok":false}
        /// </summary>
        /// <example>{"cost":0.0005,"input_characters":38,"is_byok":false}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::OpenRouter.SpeechGenerationUsage? Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechGenerationJobResponse" /> class.
        /// </summary>
        /// <param name="generationId">
        /// The generation ID of the speech request the job runs; the same value as `id`. Look up its cost with `GET /generation`.
        /// </param>
        /// <param name="id">
        /// The speech job ID, in the `gen-tts-&lt;timestamp&gt;-&lt;20 alphanumerics&gt;` generation ID format.
        /// </param>
        /// <param name="pollingUrl">
        /// Absolute URL on the job’s OpenRouter regional host. Use it as returned to poll the job with your API key.
        /// </param>
        /// <param name="status"></param>
        /// <param name="error">
        /// Why the job failed. Present once `status` is `failed`.
        /// </param>
        /// <param name="expiresAt">
        /// Unix timestamp in seconds when `url` expires. Present alongside `url` once `status` is `completed` for callers authorized to read the job’s audio content.
        /// </param>
        /// <param name="mediaType">
        /// MIME type of the generated audio (for example `audio/mpeg`). Present once `status` is `completed`.
        /// </param>
        /// <param name="url">
        /// Signed download URL for OpenRouter's stored copy of the audio, usable without an API key until `expires_at`. Anyone holding it can download the audio until it expires, so treat it like a secret. Present once `status` is `completed` for callers authorized to read the job's audio content; omitted for status-only callers such as management keys.
        /// </param>
        /// <param name="usage">
        /// Usage and cost information for the speech generation. Present once `status` is `completed` when available.<br/>
        /// Example: {"cost":0.0005,"input_characters":38,"is_byok":false}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechGenerationJobResponse(
            string generationId,
            string id,
            string pollingUrl,
            global::OpenRouter.SpeechGenerationJobResponseStatus status,
            string? error,
            global::System.DateTimeOffset? expiresAt,
            string? mediaType,
            string? url,
            global::OpenRouter.SpeechGenerationUsage? usage)
        {
            this.Error = error;
            this.ExpiresAt = expiresAt;
            this.GenerationId = generationId ?? throw new global::System.ArgumentNullException(nameof(generationId));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.MediaType = mediaType;
            this.PollingUrl = pollingUrl ?? throw new global::System.ArgumentNullException(nameof(pollingUrl));
            this.Status = status;
            this.Url = url;
            this.Usage = usage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechGenerationJobResponse" /> class.
        /// </summary>
        public SpeechGenerationJobResponse()
        {
        }

    }
}