
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// File annotation with the parsed file content<br/>
    /// Example: {"file":{"content":[{"text":"Quarterly revenue grew 12%.","type":"text"}],"hash":"abc123","name":"report.pdf"},"type":"file"}
    /// </summary>
    public sealed partial class ChatFileAnnotation
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ChatFileAnnotationFile File { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ChatFileAnnotationTypeJsonConverter))]
        public global::OpenRouter.ChatFileAnnotationType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatFileAnnotation" /> class.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatFileAnnotation(
            global::OpenRouter.ChatFileAnnotationFile file,
            global::OpenRouter.ChatFileAnnotationType type)
        {
            this.File = file ?? throw new global::System.ArgumentNullException(nameof(file));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatFileAnnotation" /> class.
        /// </summary>
        public ChatFileAnnotation()
        {
        }

    }
}