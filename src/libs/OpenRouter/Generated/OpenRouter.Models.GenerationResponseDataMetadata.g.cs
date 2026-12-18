
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Metadata stored on this generation: the request body `metadata` plus custom `trace` keys. Present only when the workspace has request metadata storage enabled and the generation has metadata.<br/>
    /// Example: {"customer_id":"cust_123"}
    /// </summary>
    public sealed partial class GenerationResponseDataMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}