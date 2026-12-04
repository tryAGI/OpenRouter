
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SpeechTimedUrlResponseVariant2
    {
        /// <summary>
        /// Character timings, present when `timestamp_granularities` includes `character`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("characters")]
        public global::System.Collections.Generic.IList<global::OpenRouter.SpeechTimestamp>? Characters { get; set; }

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
        /// Initializes a new instance of the <see cref="SpeechTimedUrlResponseVariant2" /> class.
        /// </summary>
        /// <param name="characters">
        /// Character timings, present when `timestamp_granularities` includes `character`.
        /// </param>
        /// <param name="words">
        /// Word timings, present when `timestamp_granularities` includes `word`. Grouped from character timings by splitting on whitespace, so unspaced scripts (such as Japanese or Chinese) may return one span per unspaced run.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechTimedUrlResponseVariant2(
            global::System.Collections.Generic.IList<global::OpenRouter.SpeechTimestamp>? characters,
            global::System.Collections.Generic.IList<global::OpenRouter.SpeechTimestamp>? words)
        {
            this.Characters = characters;
            this.Words = words;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechTimedUrlResponseVariant2" /> class.
        /// </summary>
        public SpeechTimedUrlResponseVariant2()
        {
        }

    }
}