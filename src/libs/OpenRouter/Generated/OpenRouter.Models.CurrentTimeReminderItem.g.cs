
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A timestamp supplied to the model while reasoning.<br/>
    /// Example: {"current_time":"2026-12-13T12:00:00Z","id":"ctr_123","type":"current_time_reminder"}
    /// </summary>
    public sealed partial class CurrentTimeReminderItem
    {
        /// <summary>
        /// Replay the original ISO 8601 timestamp with all fractional digits.<br/>
        /// Example: 2026-12-13T19:44:08.574992824Z
        /// </summary>
        /// <example>2026-12-13T19:44:08.574992824Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CurrentTime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.CurrentTimeReminderItemTypeJsonConverter))]
        public global::OpenRouter.CurrentTimeReminderItemType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentTimeReminderItem" /> class.
        /// </summary>
        /// <param name="currentTime">
        /// Replay the original ISO 8601 timestamp with all fractional digits.<br/>
        /// Example: 2026-12-13T19:44:08.574992824Z
        /// </param>
        /// <param name="id"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CurrentTimeReminderItem(
            string currentTime,
            string id,
            global::OpenRouter.CurrentTimeReminderItemType type)
        {
            this.CurrentTime = currentTime ?? throw new global::System.ArgumentNullException(nameof(currentTime));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentTimeReminderItem" /> class.
        /// </summary>
        public CurrentTimeReminderItem()
        {
        }

    }
}