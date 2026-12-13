
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The timestamp returned by the provider-hosted clock.<br/>
    /// Example: {"call_id":"call_123","id":"cco_123","output":"2026-12-13T12:00:00Z","type":"clock_call_output"}
    /// </summary>
    public sealed partial class ClockCallOutputItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Replay the original ISO 8601 timestamp with all fractional digits.<br/>
        /// Example: 2026-12-13T19:44:08.574992824Z
        /// </summary>
        /// <example>2026-12-13T19:44:08.574992824Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Output { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ClockCallOutputItemTypeJsonConverter))]
        public global::OpenRouter.ClockCallOutputItemType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClockCallOutputItem" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="id"></param>
        /// <param name="output">
        /// Replay the original ISO 8601 timestamp with all fractional digits.<br/>
        /// Example: 2026-12-13T19:44:08.574992824Z
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClockCallOutputItem(
            string callId,
            string id,
            string output,
            global::OpenRouter.ClockCallOutputItemType type)
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Output = output ?? throw new global::System.ArgumentNullException(nameof(output));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClockCallOutputItem" /> class.
        /// </summary>
        public ClockCallOutputItem()
        {
        }

    }
}