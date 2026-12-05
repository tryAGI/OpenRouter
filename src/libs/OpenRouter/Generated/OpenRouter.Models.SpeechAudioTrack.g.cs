
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// One separated track with its audio as base64.<br/>
    /// Example: {"audio":"SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjYw","description":"all speech","media_type":"audio/mpeg","type":"speaker"}
    /// </summary>
    public sealed partial class SpeechAudioTrack
    {
        /// <summary>
        /// Base64-encoded audio in the format named by `media_type`.<br/>
        /// Example: SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjYw
        /// </summary>
        /// <example>SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjYw</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Audio { get; set; }

        /// <summary>
        /// The provider's short description of the track.<br/>
        /// Example: all speech
        /// </summary>
        /// <example>all speech</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.SpeechAudioTrackTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.SpeechAudioTrackType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechAudioTrack" /> class.
        /// </summary>
        /// <param name="audio">
        /// Base64-encoded audio in the format named by `media_type`.<br/>
        /// Example: SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjYw
        /// </param>
        /// <param name="mediaType">
        /// MIME type of the generated audio (for example `audio/mpeg` for mp3 or `audio/pcm;rate=24000;channels=1` for pcm).<br/>
        /// Example: audio/mpeg
        /// </param>
        /// <param name="type">
        /// What the track holds: `speaker` (speech), `sfx` (sound effects), `bgm` (background music), or `composite` (several categories merged because the prompt asked for it).<br/>
        /// Example: speaker
        /// </param>
        /// <param name="description">
        /// The provider's short description of the track.<br/>
        /// Example: all speech
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechAudioTrack(
            string audio,
            string mediaType,
            global::OpenRouter.SpeechAudioTrackType type,
            string? description)
        {
            this.Audio = audio ?? throw new global::System.ArgumentNullException(nameof(audio));
            this.Description = description;
            this.MediaType = mediaType ?? throw new global::System.ArgumentNullException(nameof(mediaType));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechAudioTrack" /> class.
        /// </summary>
        public SpeechAudioTrack()
        {
        }

    }
}