
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PrivateEndpointListItemVariant2
    {
        /// <summary>
        /// Whether your organization manages this endpoint. `false` means your organization has a routing grant but someone else, usually OpenRouter, manages the endpoint, so get, update, delete and state-change calls return 403 `endpoint_not_managed`. Check `status` for whether the endpoint is currently routable.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_owner")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsOwner { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PrivateEndpointListItemVariant2" /> class.
        /// </summary>
        /// <param name="isOwner">
        /// Whether your organization manages this endpoint. `false` means your organization has a routing grant but someone else, usually OpenRouter, manages the endpoint, so get, update, delete and state-change calls return 403 `endpoint_not_managed`. Check `status` for whether the endpoint is currently routable.<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PrivateEndpointListItemVariant2(
            bool isOwner)
        {
            this.IsOwner = isOwner;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PrivateEndpointListItemVariant2" /> class.
        /// </summary>
        public PrivateEndpointListItemVariant2()
        {
        }

    }
}