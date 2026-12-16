
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Frames as PNG or JPEG data URLs in timestamp order, and audio as one WAV or M4A data URL.<br/>
    /// Example: {"audio":{"audio_url":"data:audio/wav;base64,UklGRg==","start_seconds":1},"frames":[{"image_url":"data:image/jpeg;base64,/9j/4AAQ","timestamp_seconds":1}]}
    /// </summary>
    public sealed partial class VideoReadResult
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio")]
        public global::OpenRouter.VideoReadResultAudio? Audio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frames")]
        public global::System.Collections.Generic.IList<global::OpenRouter.VideoReadResultFrame>? Frames { get; set; }

        /// <summary>
        /// Marks an explicit prompt-cache boundary on this content block (OpenAI-style). Everything through the block carrying this marker is part of the candidate cached prefix. Supported natively by OpenAI GPT-5.6 and newer; on providers that use Anthropic-style `cache_control`, OpenRouter converts the marker to that format automatically. `ttl` ("30m" or "12h") overrides the request-level `prompt_cache_options.ttl` for this boundary; 12h writes bill at the higher cache-write rate.<br/>
        /// Example: {"mode":"explicit","ttl":"30m"}
        /// </summary>
        /// <example>{"mode":"explicit","ttl":"30m"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_breakpoint")]
        public global::OpenRouter.PromptCacheBreakpoint? PromptCacheBreakpoint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadResult" /> class.
        /// </summary>
        /// <param name="audio"></param>
        /// <param name="frames"></param>
        /// <param name="promptCacheBreakpoint">
        /// Marks an explicit prompt-cache boundary on this content block (OpenAI-style). Everything through the block carrying this marker is part of the candidate cached prefix. Supported natively by OpenAI GPT-5.6 and newer; on providers that use Anthropic-style `cache_control`, OpenRouter converts the marker to that format automatically. `ttl` ("30m" or "12h") overrides the request-level `prompt_cache_options.ttl` for this boundary; 12h writes bill at the higher cache-write rate.<br/>
        /// Example: {"mode":"explicit","ttl":"30m"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoReadResult(
            global::OpenRouter.VideoReadResultAudio? audio,
            global::System.Collections.Generic.IList<global::OpenRouter.VideoReadResultFrame>? frames,
            global::OpenRouter.PromptCacheBreakpoint? promptCacheBreakpoint)
        {
            this.Audio = audio;
            this.Frames = frames;
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadResult" /> class.
        /// </summary>
        public VideoReadResult()
        {
        }

    }
}