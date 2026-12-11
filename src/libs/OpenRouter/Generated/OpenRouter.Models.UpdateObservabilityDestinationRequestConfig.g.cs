
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Provider-specific configuration fields to update. Masked values are ignored; unset fields keep their current value; `null` clears a field so its default applies.<br/>
    /// Example: {"baseUrl":"https://us.cloud.langfuse.com","publicKey":"pk-l...EfGh","secretKey":"sk-l...AbCd"}
    /// </summary>
    public sealed partial class UpdateObservabilityDestinationRequestConfig
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}