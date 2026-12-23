
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The push of the stored icon to the intern's Slack app.
    /// </summary>
    public sealed partial class InternIconUploadResponseSlack
    {
        /// <summary>
        /// Whether the icon also reached the intern's Slack app. The icon is stored either way.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.InternIconUploadResponseSlackOutcomeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.InternIconUploadResponseSlackOutcome Outcome { get; set; }

        /// <summary>
        /// Seconds to wait before retrying, when Slack rate-limited the push.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retryAfterSeconds")]
        public int? RetryAfterSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InternIconUploadResponseSlack" /> class.
        /// </summary>
        /// <param name="outcome">
        /// Whether the icon also reached the intern's Slack app. The icon is stored either way.
        /// </param>
        /// <param name="retryAfterSeconds">
        /// Seconds to wait before retrying, when Slack rate-limited the push.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InternIconUploadResponseSlack(
            global::OpenRouter.InternIconUploadResponseSlackOutcome outcome,
            int? retryAfterSeconds)
        {
            this.Outcome = outcome;
            this.RetryAfterSeconds = retryAfterSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InternIconUploadResponseSlack" /> class.
        /// </summary>
        public InternIconUploadResponseSlack()
        {
        }

    }
}