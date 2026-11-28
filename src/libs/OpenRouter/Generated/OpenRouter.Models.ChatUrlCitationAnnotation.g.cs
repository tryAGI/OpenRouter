
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// URL citation annotation<br/>
    /// Example: {"type":"url_citation","url_citation":{"end_index":42,"start_index":0,"title":"OpenRouter docs","url":"https://openrouter.ai/docs"}}
    /// </summary>
    public sealed partial class ChatUrlCitationAnnotation
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ChatUrlCitationAnnotationTypeJsonConverter))]
        public global::OpenRouter.ChatUrlCitationAnnotationType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url_citation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ChatUrlCitationAnnotationUrlCitation UrlCitation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatUrlCitationAnnotation" /> class.
        /// </summary>
        /// <param name="urlCitation"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatUrlCitationAnnotation(
            global::OpenRouter.ChatUrlCitationAnnotationUrlCitation urlCitation,
            global::OpenRouter.ChatUrlCitationAnnotationType type)
        {
            this.Type = type;
            this.UrlCitation = urlCitation ?? throw new global::System.ArgumentNullException(nameof(urlCitation));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatUrlCitationAnnotation" /> class.
        /// </summary>
        public ChatUrlCitationAnnotation()
        {
        }

    }
}