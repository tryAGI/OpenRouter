
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingListRefVariant1
    {
        /// <summary>
        /// Default provider list for the workspace
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("level")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingListRefVariant1LevelJsonConverter))]
        public global::OpenRouter.ProviderRoutingListRefVariant1Level Level { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingListRefVariant1" /> class.
        /// </summary>
        /// <param name="level">
        /// Default provider list for the workspace
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingListRefVariant1(
            global::OpenRouter.ProviderRoutingListRefVariant1Level level)
        {
            this.Level = level;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingListRefVariant1" /> class.
        /// </summary>
        public ProviderRoutingListRefVariant1()
        {
        }

    }
}