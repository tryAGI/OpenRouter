
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Let GPT-6.3 Astra manage its time until the deadline. Requires the hosted clock instead of reasoning effort.<br/>
    /// Example: {"deadline":"24h"}
    /// </summary>
    public sealed partial class PersistentReasoning
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deadline")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.PersistentReasoningDeadlineJsonConverter))]
        public global::OpenRouter.PersistentReasoningDeadline Deadline { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentReasoning" /> class.
        /// </summary>
        /// <param name="deadline"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistentReasoning(
            global::OpenRouter.PersistentReasoningDeadline deadline)
        {
            this.Deadline = deadline;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentReasoning" /> class.
        /// </summary>
        public PersistentReasoning()
        {
        }

    }
}