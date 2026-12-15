
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"data":[{"allowed_values":["ads","infra","search"],"is_values_locked":true,"key":"team"}]}
    /// </summary>
    public sealed partial class ListApiKeyTagsResponse
    {
        /// <summary>
        /// Defined tag keys, sorted by key
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ApiKeyTag> Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListApiKeyTagsResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// Defined tag keys, sorted by key
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListApiKeyTagsResponse(
            global::System.Collections.Generic.IList<global::OpenRouter.ApiKeyTag> data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListApiKeyTagsResponse" /> class.
        /// </summary>
        public ListApiKeyTagsResponse()
        {
        }

    }
}