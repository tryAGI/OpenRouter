
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Web search citation annotation<br/>
    /// Example: {"type":"web_search_citation","web_search_citation":{"cited_text":"OpenRouter provides a unified API.","title":"OpenRouter docs","url":"https://openrouter.ai/docs"}}
    /// </summary>
    public sealed partial class ChatWebSearchCitationAnnotation
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ChatWebSearchCitationAnnotationTypeJsonConverter))]
        public global::OpenRouter.ChatWebSearchCitationAnnotationType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("web_search_citation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ChatWebSearchCitationAnnotationWebSearchCitation WebSearchCitation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatWebSearchCitationAnnotation" /> class.
        /// </summary>
        /// <param name="webSearchCitation"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatWebSearchCitationAnnotation(
            global::OpenRouter.ChatWebSearchCitationAnnotationWebSearchCitation webSearchCitation,
            global::OpenRouter.ChatWebSearchCitationAnnotationType type)
        {
            this.Type = type;
            this.WebSearchCitation = webSearchCitation ?? throw new global::System.ArgumentNullException(nameof(webSearchCitation));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatWebSearchCitationAnnotation" /> class.
        /// </summary>
        public ChatWebSearchCitationAnnotation()
        {
        }

    }
}