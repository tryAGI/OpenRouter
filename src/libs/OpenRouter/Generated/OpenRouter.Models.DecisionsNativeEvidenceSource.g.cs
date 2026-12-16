
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionsNativeEvidenceSource
    {
        /// <summary>
        /// Zero-based content block index, or null for plain text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("block")]
        public int? Block { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        public int? End { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Message { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public global::System.Collections.Generic.IList<global::OpenRouter.DecisionsNativePathSegment>? Path { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        public int? Start { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsNativeEvidenceSource" /> class.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="block">
        /// Zero-based content block index, or null for plain text.
        /// </param>
        /// <param name="end"></param>
        /// <param name="path"></param>
        /// <param name="start"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsNativeEvidenceSource(
            int message,
            int? block,
            int? end,
            global::System.Collections.Generic.IList<global::OpenRouter.DecisionsNativePathSegment>? path,
            int? start)
        {
            this.Block = block;
            this.End = end;
            this.Message = message;
            this.Path = path;
            this.Start = start;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsNativeEvidenceSource" /> class.
        /// </summary>
        public DecisionsNativeEvidenceSource()
        {
        }

    }
}