
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateProviderRoutingConfigRequestDefaultItemVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UpdateProviderRoutingConfigRequestDefaultItemVariant1TypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant1Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequestDefaultItemVariant1" /> class.
        /// </summary>
        /// <param name="provider"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProviderRoutingConfigRequestDefaultItemVariant1(
            string provider,
            global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant1Type type)
        {
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequestDefaultItemVariant1" /> class.
        /// </summary>
        public UpdateProviderRoutingConfigRequestDefaultItemVariant1()
        {
        }

    }
}