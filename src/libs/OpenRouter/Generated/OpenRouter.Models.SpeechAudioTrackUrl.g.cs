
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// One separated track as a signed download URL.<br/>
    /// Example: {"description":"background music","expires_at":1748458800,"media_type":"audio/mpeg","type":"bgm","url":"https://openrouter.ai/api/v1/audio/speech/media/abcdefghijklmnopqrstuvwxyz0123456789abcdefg"}
    /// </summary>
    public sealed partial class SpeechAudioTrackUrl
    {
        /// <summary>
        /// The provider's short description of the track.<br/>
        /// Example: all speech
        /// </summary>
        /// <example>all speech</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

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
        /// What the track holds: `speaker` (speech), `sfx` (sound effects), `bgm` (background music), or `composite` (several categories merged because the prompt asked for it).<br/>
        /// Example: speaker
        /// </summary>
        /// <example>speaker</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.SpeechAudioTrackUrlTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.SpeechAudioTrackUrlType Type { get; set; }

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
        /// Initializes a new instance of the <see cref="SpeechAudioTrackUrl" /> class.
        /// </summary>
        /// <param name="expiresAt">
        /// Unix timestamp (seconds) when the signed download URL expires.<br/>
        /// Example: 1748458800
        /// </param>
        /// <param name="mediaType">
        /// MIME type of the generated audio (for example `audio/mpeg` for mp3 or `audio/pcm;rate=24000;channels=1` for pcm).<br/>
        /// Example: audio/mpeg
        /// </param>
        /// <param name="type">
        /// What the track holds: `speaker` (speech), `sfx` (sound effects), `bgm` (background music), or `composite` (several categories merged because the prompt asked for it).<br/>
        /// Example: speaker
        /// </param>
        /// <param name="url">
        /// Signed download URL for the generated audio, valid until `expires_at` (up to 24 hours).<br/>
        /// Example: https://openrouter.ai/api/v1/audio/speech/media/abcdefghijklmnopqrstuvwxyz0123456789abcdefg
        /// </param>
        /// <param name="description">
        /// The provider's short description of the track.<br/>
        /// Example: all speech
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechAudioTrackUrl(
            global::System.DateTimeOffset expiresAt,
            string mediaType,
            global::OpenRouter.SpeechAudioTrackUrlType type,
            string url,
            string? description)
        {
            this.Description = description;
            this.ExpiresAt = expiresAt;
            this.MediaType = mediaType ?? throw new global::System.ArgumentNullException(nameof(mediaType));
            this.Type = type;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechAudioTrackUrl" /> class.
        /// </summary>
        public SpeechAudioTrackUrl()
        {
        }

    }
}