
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The absolute deadline assigned to this turn.<br/>
    /// Example: {"deadline":"2026-12-13T12:00:00Z","id":"rd_123","reason":"activated","type":"reasoning_deadline"}
    /// </summary>
    public sealed partial class ReasoningDeadlineItem
    {
        /// <summary>
        /// Replay the original ISO 8601 timestamp with all fractional digits.<br/>
        /// Example: 2026-12-13T19:44:08.574992824Z
        /// </summary>
        /// <example>2026-12-13T19:44:08.574992824Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("deadline")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Deadline { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ReasoningDeadlineItemReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ReasoningDeadlineItemReason Reason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ReasoningDeadlineItemTypeJsonConverter))]
        public global::OpenRouter.ReasoningDeadlineItemType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReasoningDeadlineItem" /> class.
        /// </summary>
        /// <param name="deadline">
        /// Replay the original ISO 8601 timestamp with all fractional digits.<br/>
        /// Example: 2026-12-13T19:44:08.574992824Z
        /// </param>
        /// <param name="id"></param>
        /// <param name="reason"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReasoningDeadlineItem(
            string deadline,
            string id,
            global::OpenRouter.ReasoningDeadlineItemReason reason,
            global::OpenRouter.ReasoningDeadlineItemType type)
        {
            this.Deadline = deadline ?? throw new global::System.ArgumentNullException(nameof(deadline));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Reason = reason;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReasoningDeadlineItem" /> class.
        /// </summary>
        public ReasoningDeadlineItem()
        {
        }

    }
}