
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InternIconUploadResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("icon")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.InternIconUploadResponseIcon Icon { get; set; }

        /// <summary>
        /// The push of the stored icon to the intern's Slack app.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("slack")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.InternIconUploadResponseSlack Slack { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InternIconUploadResponse" /> class.
        /// </summary>
        /// <param name="icon"></param>
        /// <param name="slack">
        /// The push of the stored icon to the intern's Slack app.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InternIconUploadResponse(
            global::OpenRouter.InternIconUploadResponseIcon icon,
            global::OpenRouter.InternIconUploadResponseSlack slack)
        {
            this.Icon = icon ?? throw new global::System.ArgumentNullException(nameof(icon));
            this.Slack = slack ?? throw new global::System.ArgumentNullException(nameof(slack));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InternIconUploadResponse" /> class.
        /// </summary>
        public InternIconUploadResponse()
        {
        }

    }
}