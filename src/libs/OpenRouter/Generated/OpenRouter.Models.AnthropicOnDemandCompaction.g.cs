
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Return a signed summary of the conversation for replay in a later request.<br/>
    /// Example: {"type":"summarize"}
    /// </summary>
    public sealed partial class AnthropicOnDemandCompaction
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnthropicOnDemandCompactionTypeJsonConverter))]
        public global::OpenRouter.AnthropicOnDemandCompactionType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicOnDemandCompaction" /> class.
        /// </summary>
        /// <param name="instructions"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicOnDemandCompaction(
            string? instructions,
            global::OpenRouter.AnthropicOnDemandCompactionType type)
        {
            this.Instructions = instructions;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicOnDemandCompaction" /> class.
        /// </summary>
        public AnthropicOnDemandCompaction()
        {
        }

    }
}