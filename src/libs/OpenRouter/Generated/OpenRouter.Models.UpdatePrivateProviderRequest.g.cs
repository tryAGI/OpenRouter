
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdatePrivateProviderRequest
    {
        /// <summary>
        /// HTTPS base URL of an OpenAI-compatible API, used by private endpoints under this provider that set no URL of their own. Without it, each endpoint must set its own. Private, internal, metadata and OpenRouter hosts are rejected.<br/>
        /// Example: https://inference.example.com/v1
        /// </summary>
        /// <example>https://inference.example.com/v1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_url")]
        public string? BaseUrl { get; set; }

        /// <summary>
        /// Example: Acme
        /// </summary>
        /// <example>Acme</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Fixed headers sent on every request to this provider, including endpoint validation, such as an integration or tenant ID. Values are not treated as secrets, so never put a credential or personal data here. An update replaces the whole set, and an empty object clears it. Changing the set clears the validation of the endpoints under this provider. Credential, transport and OpenRouter headers are rejected. Responses never return this field.<br/>
        /// Example: {"X-Tenant-Id":"acme-prod"}
        /// </summary>
        /// <example>{"X-Tenant-Id":"acme-prod"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("extra_upstream_headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? ExtraUpstreamHeaders { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePrivateProviderRequest" /> class.
        /// </summary>
        /// <param name="baseUrl">
        /// HTTPS base URL of an OpenAI-compatible API, used by private endpoints under this provider that set no URL of their own. Without it, each endpoint must set its own. Private, internal, metadata and OpenRouter hosts are rejected.<br/>
        /// Example: https://inference.example.com/v1
        /// </param>
        /// <param name="displayName">
        /// Example: Acme
        /// </param>
        /// <param name="extraUpstreamHeaders">
        /// Fixed headers sent on every request to this provider, including endpoint validation, such as an integration or tenant ID. Values are not treated as secrets, so never put a credential or personal data here. An update replaces the whole set, and an empty object clears it. Changing the set clears the validation of the endpoints under this provider. Credential, transport and OpenRouter headers are rejected. Responses never return this field.<br/>
        /// Example: {"X-Tenant-Id":"acme-prod"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdatePrivateProviderRequest(
            string? baseUrl,
            string? displayName,
            global::System.Collections.Generic.Dictionary<string, string>? extraUpstreamHeaders)
        {
            this.BaseUrl = baseUrl;
            this.DisplayName = displayName;
            this.ExtraUpstreamHeaders = extraUpstreamHeaders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePrivateProviderRequest" /> class.
        /// </summary>
        public UpdatePrivateProviderRequest()
        {
        }

    }
}