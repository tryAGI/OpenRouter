
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// This workspace's rules for the tags on API keys. The organization's rules apply on top. Replaced as a whole: send every field. A policy that members could not meet together with the organization's returns 400.
    /// </summary>
    public sealed partial class UpdateWorkspaceRequestApiKeyTagPolicy
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}