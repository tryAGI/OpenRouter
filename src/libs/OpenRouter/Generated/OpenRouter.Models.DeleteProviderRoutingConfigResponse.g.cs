
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeleteProviderRoutingConfigResponse
    {
        /// <summary>
        /// True when the request deleted the routing configuration<br/>
        /// Example: true
        /// </summary>
        /// <default>true</default>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted")]
        public bool Deleted { get; set; } = true;

        /// <summary>
        /// Unique identifier of the deleted routing configuration<br/>
        /// Example: 7f1d9c6a-8c34-4a5b-9e8e-1f6d0b4e2a11
        /// </summary>
        /// <example>7f1d9c6a-8c34-4a5b-9e8e-1f6d0b4e2a11</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteProviderRoutingConfigResponse" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the deleted routing configuration<br/>
        /// Example: 7f1d9c6a-8c34-4a5b-9e8e-1f6d0b4e2a11
        /// </param>
        /// <param name="deleted">
        /// True when the request deleted the routing configuration<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteProviderRoutingConfigResponse(
            global::System.Guid id,
            bool deleted = true)
        {
            this.Deleted = deleted;
            this.Id = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteProviderRoutingConfigResponse" /> class.
        /// </summary>
        public DeleteProviderRoutingConfigResponse()
        {
        }

        /// <summary>
        /// Creates a new <see cref="DeleteProviderRoutingConfigResponse"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static DeleteProviderRoutingConfigResponse FromId(global::System.Guid id)
        {
            return new DeleteProviderRoutingConfigResponse
            {
                Id = id,
            };
        }

    }
}