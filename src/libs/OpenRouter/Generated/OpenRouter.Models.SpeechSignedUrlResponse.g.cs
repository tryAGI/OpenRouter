
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// JSON response containing a signed download URL for generated speech audio.<br/>
    /// Example: {"expires_at":1748458800,"media_type":"audio/mpeg","url":"https://openrouter.ai/api/v1/audio/speech/media/abcdefghijklmnopqrstuvwxyz0123456789abcdefg"}
    /// </summary>
    public sealed partial class SpeechSignedUrlResponse
    {
        /// <summary>
        /// Unix timestamp (seconds) when the signed download URL expires.<br/>
        /// Example: 1748458800
        /// </summary>
        /// <example>1748458800</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UnixTimestampJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTimeOffset ExpiresAt { get; set; }

        /// <summary>
        /// MIME type of the generated audio (for example `audio/mpeg` for mp3 or `audio/pcm;rate=24000;channels=1` for pcm).<br/>
        /// Example: audio/mpeg
        /// </summary>
        /// <example>audio/mpeg</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("media_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MediaType { get; set; }

        /// <summary>
        /// Signed download URL for the generated audio, valid until `expires_at` (up to 24 hours).<br/>
        /// Example: https://openrouter.ai/api/v1/audio/speech/media/abcdefghijklmnopqrstuvwxyz0123456789abcdefg
        /// </summary>
        /// <example>https://openrouter.ai/api/v1/audio/speech/media/abcdefghijklmnopqrstuvwxyz0123456789abcdefg</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechSignedUrlResponse" /> class.
        /// </summary>
        /// <param name="expiresAt">
        /// Unix timestamp (seconds) when the signed download URL expires.<br/>
        /// Example: 1748458800
        /// </param>
        /// <param name="mediaType">
        /// MIME type of the generated audio (for example `audio/mpeg` for mp3 or `audio/pcm;rate=24000;channels=1` for pcm).<br/>
        /// Example: audio/mpeg
        /// </param>
        /// <param name="url">
        /// Signed download URL for the generated audio, valid until `expires_at` (up to 24 hours).<br/>
        /// Example: https://openrouter.ai/api/v1/audio/speech/media/abcdefghijklmnopqrstuvwxyz0123456789abcdefg
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechSignedUrlResponse(
            global::System.DateTimeOffset expiresAt,
            string mediaType,
            string url)
        {
            this.ExpiresAt = expiresAt;
            this.MediaType = mediaType ?? throw new global::System.ArgumentNullException(nameof(mediaType));
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechSignedUrlResponse" /> class.
        /// </summary>
        public SpeechSignedUrlResponse()
        {
        }

    }
}