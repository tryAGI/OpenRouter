
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingProblemVariant2
    {
        /// <summary>
        /// The provider has no live endpoint for this entry type.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingProblemVariant2CodeJsonConverter))]
        public global::OpenRouter.ProviderRoutingProblemVariant2Code Code { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entry")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ProviderRoutingProblemVariant2Entry Entry { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("list")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingListRefJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ProviderRoutingListRef List { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingProblemVariant2" /> class.
        /// </summary>
        /// <param name="entry"></param>
        /// <param name="list"></param>
        /// <param name="code">
        /// The provider has no live endpoint for this entry type.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingProblemVariant2(
            global::OpenRouter.ProviderRoutingProblemVariant2Entry entry,
            global::OpenRouter.ProviderRoutingListRef list,
            global::OpenRouter.ProviderRoutingProblemVariant2Code code)
        {
            this.Code = code;
            this.Entry = entry ?? throw new global::System.ArgumentNullException(nameof(entry));
            this.List = list;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingProblemVariant2" /> class.
        /// </summary>
        public ProviderRoutingProblemVariant2()
        {
        }

    }
}