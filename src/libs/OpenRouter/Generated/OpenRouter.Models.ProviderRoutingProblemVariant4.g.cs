
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingProblemVariant4
    {
        /// <summary>
        /// No live model accessible to this account matches this permaslug.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingProblemVariant4CodeJsonConverter))]
        public global::OpenRouter.ProviderRoutingProblemVariant4Code Code { get; set; }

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
        /// Initializes a new instance of the <see cref="ProviderRoutingProblemVariant4" /> class.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="code">
        /// No live model accessible to this account matches this permaslug.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingProblemVariant4(
            global::OpenRouter.ProviderRoutingListRef list,
            global::OpenRouter.ProviderRoutingProblemVariant4Code code)
        {
            this.Code = code;
            this.List = list;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingProblemVariant4" /> class.
        /// </summary>
        public ProviderRoutingProblemVariant4()
        {
        }

    }
}