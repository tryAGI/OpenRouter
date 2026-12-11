
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateProviderRoutingConfigRequestDefaultItemVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("split")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant2SplitItem> Split { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequestDefaultItemVariant2" /> class.
        /// </summary>
        /// <param name="split"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProviderRoutingConfigRequestDefaultItemVariant2(
            global::System.Collections.Generic.IList<global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant2SplitItem> split)
        {
            this.Split = split ?? throw new global::System.ArgumentNullException(nameof(split));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequestDefaultItemVariant2" /> class.
        /// </summary>
        public UpdateProviderRoutingConfigRequestDefaultItemVariant2()
        {
        }

    }
}