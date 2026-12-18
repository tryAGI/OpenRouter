
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"data":[{"created_at":"2026-10-21T10:30:00.000Z","enabled":true,"id":"019a3b2c-1d4e-7f60-8a9b-0c1d2e3f4a5b","sample_percent":10,"source_model":"anthropic/claude-opus-5.5-20260921","target_byok_key_id":null,"target_endpoint_id":"7f1e2d3c-4b5a-4c6d-8e7f-901234567890","target_model":null,"updated_at":"2026-10-21T10:30:00.000Z","workspace_id":"550e8400-e29b-41d4-a716-446655440000"}]}
    /// </summary>
    public sealed partial class ListShadowRulesResponse
    {
        /// <summary>
        /// The workspace shadow rules, oldest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ShadowRule> Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListShadowRulesResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// The workspace shadow rules, oldest first.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListShadowRulesResponse(
            global::System.Collections.Generic.IList<global::OpenRouter.ShadowRule> data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListShadowRulesResponse" /> class.
        /// </summary>
        public ListShadowRulesResponse()
        {
        }

    }
}