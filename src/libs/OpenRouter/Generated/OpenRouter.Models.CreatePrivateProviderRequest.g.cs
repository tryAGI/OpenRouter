
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A private provider serves only your organization, so its endpoints are recorded as retaining no prompts, training on none and publishing none, and pass every data-policy filter your account or guardrails apply.<br/>
    /// Example: {"base_url":"https://inference.example.com/v1","display_name":"Acme","name":"Acme","slug":"acme"}
    /// </summary>
    public sealed partial class CreatePrivateProviderRequest
    {
        /// <summary>
        /// HTTPS base URL of an OpenAI-compatible API, used by private endpoints under this provider that set no URL of their own. Without it, each endpoint must set its own. Private, internal, metadata and OpenRouter hosts are rejected.<br/>
        /// Example: https://inference.example.com/v1
        /// </summary>
        /// <example>https://inference.example.com/v1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_url")]
        public string? BaseUrl { get; set; }

        /// <summary>
        /// Defaults to `name`.<br/>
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
        /// Provider name, shown in your activity, logs and Broadcast output. 2-64 letters, numbers, spaces, dots, underscores or hyphens. Cannot be changed later. Neither the name nor its slug may match a public provider name or slug (case-insensitive); other customers may use the same name.<br/>
        /// Example: Acme
        /// </summary>
        /// <example>Acme</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 2-64 lowercase letters and numbers, separated by single hyphens. Cannot be changed later. Defaults to the name lowercased, with every run of other characters replaced by a hyphen (`Acme Inference` becomes `acme-inference`).<br/>
        /// Example: acme
        /// </summary>
        /// <example>acme</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("slug")]
        public string? Slug { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePrivateProviderRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Provider name, shown in your activity, logs and Broadcast output. 2-64 letters, numbers, spaces, dots, underscores or hyphens. Cannot be changed later. Neither the name nor its slug may match a public provider name or slug (case-insensitive); other customers may use the same name.<br/>
        /// Example: Acme
        /// </param>
        /// <param name="baseUrl">
        /// HTTPS base URL of an OpenAI-compatible API, used by private endpoints under this provider that set no URL of their own. Without it, each endpoint must set its own. Private, internal, metadata and OpenRouter hosts are rejected.<br/>
        /// Example: https://inference.example.com/v1
        /// </param>
        /// <param name="displayName">
        /// Defaults to `name`.<br/>
        /// Example: Acme
        /// </param>
        /// <param name="extraUpstreamHeaders">
        /// Fixed headers sent on every request to this provider, including endpoint validation, such as an integration or tenant ID. Values are not treated as secrets, so never put a credential or personal data here. An update replaces the whole set, and an empty object clears it. Changing the set clears the validation of the endpoints under this provider. Credential, transport and OpenRouter headers are rejected. Responses never return this field.<br/>
        /// Example: {"X-Tenant-Id":"acme-prod"}
        /// </param>
        /// <param name="slug">
        /// 2-64 lowercase letters and numbers, separated by single hyphens. Cannot be changed later. Defaults to the name lowercased, with every run of other characters replaced by a hyphen (`Acme Inference` becomes `acme-inference`).<br/>
        /// Example: acme
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePrivateProviderRequest(
            string name,
            string? baseUrl,
            string? displayName,
            global::System.Collections.Generic.Dictionary<string, string>? extraUpstreamHeaders,
            string? slug)
        {
            this.BaseUrl = baseUrl;
            this.DisplayName = displayName;
            this.ExtraUpstreamHeaders = extraUpstreamHeaders;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Slug = slug;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePrivateProviderRequest" /> class.
        /// </summary>
        public CreatePrivateProviderRequest()
        {
        }

    }
}