
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Reference video input object<br/>
    /// Example: {"url":"https://example.com/clip.mp4"}
    /// </summary>
    public sealed partial class SpeechInputReferenceVideoInput
    {
        /// <summary>
        /// Public http(s) URL of the reference video. The provider downloads it; OpenRouter does not fetch it, and data URIs are rejected.<br/>
        /// Example: https://example.com/clip.mp4
        /// </summary>
        /// <example>https://example.com/clip.mp4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechInputReferenceVideoInput" /> class.
        /// </summary>
        /// <param name="url">
        /// Public http(s) URL of the reference video. The provider downloads it; OpenRouter does not fetch it, and data URIs are rejected.<br/>
        /// Example: https://example.com/clip.mp4
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechInputReferenceVideoInput(
            string url)
        {
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechInputReferenceVideoInput" /> class.
        /// </summary>
        public SpeechInputReferenceVideoInput()
        {
        }

    }
}