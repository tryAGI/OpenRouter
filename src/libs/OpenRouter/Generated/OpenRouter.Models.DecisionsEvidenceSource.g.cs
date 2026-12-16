
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A text range located by a path (optionally relative to a message) or by a message and block pair.
    /// </summary>
    public sealed partial class DecisionsEvidenceSource
    {
        /// <summary>
        /// Zero-based content block index within the specified message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("block")]
        public int? Block { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int End { get; set; }

        /// <summary>
        /// Zero-based message index in the input.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public int? Message { get; set; }

        /// <summary>
        /// Field names and array indices from state, or from the specified message, to the source text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<string, int?>>? Path { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Start { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsEvidenceSource" /> class.
        /// </summary>
        /// <param name="end"></param>
        /// <param name="start"></param>
        /// <param name="block">
        /// Zero-based content block index within the specified message.
        /// </param>
        /// <param name="message">
        /// Zero-based message index in the input.
        /// </param>
        /// <param name="path">
        /// Field names and array indices from state, or from the specified message, to the source text.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsEvidenceSource(
            int end,
            int start,
            int? block,
            int? message,
            global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<string, int?>>? path)
        {
            this.Block = block;
            this.End = end;
            this.Message = message;
            this.Path = path;
            this.Start = start;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsEvidenceSource" /> class.
        /// </summary>
        public DecisionsEvidenceSource()
        {
        }

    }
}