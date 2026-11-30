
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RerankModelsListResponseVariant2
    {
        /// <summary>
        /// List of available rerank models
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::System.Collections.Generic.IList<global::OpenRouter.RerankModel>? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RerankModelsListResponseVariant2" /> class.
        /// </summary>
        /// <param name="data">
        /// List of available rerank models
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RerankModelsListResponseVariant2(
            global::System.Collections.Generic.IList<global::OpenRouter.RerankModel>? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RerankModelsListResponseVariant2" /> class.
        /// </summary>
        public RerankModelsListResponseVariant2()
        {
        }

    }
}