
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListProviderRoutingConfigsResponse
    {
        /// <summary>
        /// Routing configurations that the management key can access
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.ProviderRoutingConfigSummary> Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListProviderRoutingConfigsResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// Routing configurations that the management key can access
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListProviderRoutingConfigsResponse(
            global::System.Collections.Generic.IList<global::OpenRouter.ProviderRoutingConfigSummary> data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListProviderRoutingConfigsResponse" /> class.
        /// </summary>
        public ListProviderRoutingConfigsResponse()
        {
        }

    }
}