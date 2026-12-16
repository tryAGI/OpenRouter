
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A video your app holds. The model reads it through `video_read` calls instead of receiving the file. Requires the `video_read` tool.<br/>
    /// Example: {"execution":"client","type":"input_video_reference","video_id":"checkout"}
    /// </summary>
    public sealed partial class InputVideoReference
    {
        /// <summary>
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </summary>
        /// <example>client</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.InputVideoReferenceExecutionJsonConverter))]
        public global::OpenRouter.InputVideoReferenceExecution Execution { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.InputVideoReferenceTypeJsonConverter))]
        public global::OpenRouter.InputVideoReferenceType Type { get; set; }

        /// <summary>
        /// Your own identifier for the video. It is never resolved by OpenRouter or OpenAI.<br/>
        /// Example: checkout
        /// </summary>
        /// <example>checkout</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VideoId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InputVideoReference" /> class.
        /// </summary>
        /// <param name="videoId">
        /// Your own identifier for the video. It is never resolved by OpenRouter or OpenAI.<br/>
        /// Example: checkout
        /// </param>
        /// <param name="execution">
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </param>
        /// <param name="promptCacheBreakpoint">
        /// Marks an explicit prompt-cache boundary on this content block (OpenAI-style). Everything through the block carrying this marker is part of the candidate cached prefix. Supported natively by OpenAI GPT-5.6 and newer; on providers that use Anthropic-style `cache_control`, OpenRouter converts the marker to that format automatically. `ttl` ("30m" or "12h") overrides the request-level `prompt_cache_options.ttl` for this boundary; 12h writes bill at the higher cache-write rate.<br/>
        /// Example: {"mode":"explicit","ttl":"30m"}
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InputVideoReference(
            string videoId,
            global::OpenRouter.InputVideoReferenceExecution execution,
            global::OpenRouter.PromptCacheBreakpoint? promptCacheBreakpoint,
            global::OpenRouter.InputVideoReferenceType type)
        {
            this.Execution = execution;
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
            this.Type = type;
            this.VideoId = videoId ?? throw new global::System.ArgumentNullException(nameof(videoId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InputVideoReference" /> class.
        /// </summary>
        public InputVideoReference()
        {
        }

    }
}