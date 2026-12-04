
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SpeechTimestamp
    {
        /// <summary>
        /// End time in seconds from the beginning of the audio<br/>
        /// Example: 0.42F
        /// </summary>
        /// <example>0.42F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double End { get; set; }

        /// <summary>
        /// Start time in seconds from the beginning of the audio<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Start { get; set; }

        /// <summary>
        /// The aligned input word or character (follows the input text, not normalized spoken text)<br/>
        /// Example: Hello
        /// </summary>
        /// <example>Hello</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechTimestamp" /> class.
        /// </summary>
        /// <param name="end">
        /// End time in seconds from the beginning of the audio<br/>
        /// Example: 0.42F
        /// </param>
        /// <param name="start">
        /// Start time in seconds from the beginning of the audio<br/>
        /// Example: 0
        /// </param>
        /// <param name="text">
        /// The aligned input word or character (follows the input text, not normalized spoken text)<br/>
        /// Example: Hello
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechTimestamp(
            double end,
            double start,
            string text)
        {
            this.End = end;
            this.Start = start;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechTimestamp" /> class.
        /// </summary>
        public SpeechTimestamp()
        {
        }

    }
}