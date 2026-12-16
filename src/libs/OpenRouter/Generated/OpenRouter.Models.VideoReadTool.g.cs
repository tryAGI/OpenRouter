
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Lets GPT-6.3 Astra ask your app for frames and audio from a video you reference with `input_video_reference`. Supply it once.<br/>
    /// Example: {"execution":"client","type":"video_read"}
    /// </summary>
    public sealed partial class VideoReadTool
    {
        /// <summary>
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </summary>
        /// <example>client</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoReadToolExecutionJsonConverter))]
        public global::OpenRouter.VideoReadToolExecution Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoReadToolTypeJsonConverter))]
        public global::OpenRouter.VideoReadToolType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadTool" /> class.
        /// </summary>
        /// <param name="execution">
        /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
        /// Example: client
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoReadTool(
            global::OpenRouter.VideoReadToolExecution execution,
            global::OpenRouter.VideoReadToolType type)
        {
            this.Execution = execution;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadTool" /> class.
        /// </summary>
        public VideoReadTool()
        {
        }

    }
}