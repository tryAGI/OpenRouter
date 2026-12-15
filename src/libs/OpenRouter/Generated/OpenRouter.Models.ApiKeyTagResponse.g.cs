
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"data":{"allowed_values":["ads","infra","search"],"is_values_locked":true,"key":"team"}}
    /// </summary>
    public sealed partial class ApiKeyTagResponse
    {
        /// <summary>
        /// An organization-wide tag key definition. It sets which values API keys may carry for the key; the tags on a single API key are set with `PATCH /api/v1/keys/{hash}`.<br/>
        /// Example: {"allowed_values":["ads","infra","search"],"is_values_locked":true,"key":"team"}
        /// </summary>
        /// <example>{"allowed_values":["ads","infra","search"],"is_values_locked":true,"key":"team"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ApiKeyTag Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyTagResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// An organization-wide tag key definition. It sets which values API keys may carry for the key; the tags on a single API key are set with `PATCH /api/v1/keys/{hash}`.<br/>
        /// Example: {"allowed_values":["ads","infra","search"],"is_values_locked":true,"key":"team"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeyTagResponse(
            global::OpenRouter.ApiKeyTag data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyTagResponse" /> class.
        /// </summary>
        public ApiKeyTagResponse()
        {
        }

    }
}