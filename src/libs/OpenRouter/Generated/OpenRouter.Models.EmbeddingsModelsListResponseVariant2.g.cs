
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EmbeddingsModelsListResponseVariant2
    {
        /// <summary>
        /// List of embeddings models
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::System.Collections.Generic.IList<global::OpenRouter.EmbeddingsModel>? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddingsModelsListResponseVariant2" /> class.
        /// </summary>
        /// <param name="data">
        /// List of embeddings models
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EmbeddingsModelsListResponseVariant2(
            global::System.Collections.Generic.IList<global::OpenRouter.EmbeddingsModel>? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddingsModelsListResponseVariant2" /> class.
        /// </summary>
        public EmbeddingsModelsListResponseVariant2()
        {
        }

    }
}