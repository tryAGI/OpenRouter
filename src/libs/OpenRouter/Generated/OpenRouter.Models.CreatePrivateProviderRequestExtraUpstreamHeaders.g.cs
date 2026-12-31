
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Fixed headers sent on every request to this provider, including endpoint validation, such as an integration or tenant ID. Values are not treated as secrets, so never put a credential or personal data here. An update replaces the whole set, and an empty object clears it. Changing the set clears the validation of the endpoints under this provider. Credential, transport and OpenRouter headers are rejected. Responses never return this field.<br/>
    /// Example: {"X-Tenant-Id":"acme-prod"}
    /// </summary>
    public sealed partial class CreatePrivateProviderRequestExtraUpstreamHeaders
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}