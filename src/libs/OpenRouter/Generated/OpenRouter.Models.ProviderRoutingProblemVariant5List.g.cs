
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingProblemVariant5List
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("level")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingProblemVariant5ListLevelJsonConverter))]
        public global::OpenRouter.ProviderRoutingProblemVariant5ListLevel Level { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingProblemVariant5List" /> class.
        /// </summary>
        /// <param name="level"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingProblemVariant5List(
            global::OpenRouter.ProviderRoutingProblemVariant5ListLevel level)
        {
            this.Level = level;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingProblemVariant5List" /> class.
        /// </summary>
        public ProviderRoutingProblemVariant5List()
        {
        }

    }
}