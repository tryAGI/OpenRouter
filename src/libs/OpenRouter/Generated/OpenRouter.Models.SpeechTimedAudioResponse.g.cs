
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// JSON response for a request with `timestamp_granularities`: the audio as base64 plus the requested timings.<br/>
    /// Example: {"audio":"SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjYw","media_type":"audio/mpeg","words":[{"end":0.42,"start":0,"text":"Hello"}]}
    /// </summary>
    public sealed partial class SpeechTimedAudioResponse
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
        /// Character timings, present when `timestamp_granularities` includes `character`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("characters")]
        public global::System.Collections.Generic.IList<global::OpenRouter.SpeechTimestamp>? Characters { get; set; }

        /// <summary>
        /// MIME type of the generated audio (for example `audio/mpeg` for mp3 or `audio/pcm;rate=24000;channels=1` for pcm).<br/>
        /// Example: audio/mpeg
        /// </summary>
        /// <example>audio/mpeg</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("media_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MediaType { get; set; }

        /// <summary>
        /// Word timings, present when `timestamp_granularities` includes `word`. Grouped from character timings by splitting on whitespace, so unspaced scripts (such as Japanese or Chinese) may return one span per unspaced run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("words")]
        public global::System.Collections.Generic.IList<global::OpenRouter.SpeechTimestamp>? Words { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechTimedAudioResponse" /> class.
        /// </summary>
        /// <param name="audio">
        /// Base64-encoded audio in the format named by `media_type`.<br/>
        /// Example: SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjYw
        /// </param>
        /// <param name="mediaType">
        /// MIME type of the generated audio (for example `audio/mpeg` for mp3 or `audio/pcm;rate=24000;channels=1` for pcm).<br/>
        /// Example: audio/mpeg
        /// </param>
        /// <param name="characters">
        /// Character timings, present when `timestamp_granularities` includes `character`.
        /// </param>
        /// <param name="words">
        /// Word timings, present when `timestamp_granularities` includes `word`. Grouped from character timings by splitting on whitespace, so unspaced scripts (such as Japanese or Chinese) may return one span per unspaced run.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechTimedAudioResponse(
            string audio,
            string mediaType,
            global::System.Collections.Generic.IList<global::OpenRouter.SpeechTimestamp>? characters,
            global::System.Collections.Generic.IList<global::OpenRouter.SpeechTimestamp>? words)
        {
            this.Audio = audio ?? throw new global::System.ArgumentNullException(nameof(audio));
            this.Characters = characters;
            this.MediaType = mediaType ?? throw new global::System.ArgumentNullException(nameof(mediaType));
            this.Words = words;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechTimedAudioResponse" /> class.
        /// </summary>
        public SpeechTimedAudioResponse()
        {
        }

    }
}