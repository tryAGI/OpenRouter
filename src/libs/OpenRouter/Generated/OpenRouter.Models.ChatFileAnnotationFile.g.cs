
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ChatFileAnnotationFile
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.OneOf<global::OpenRouter.ChatFileAnnotationFileContentItemVariant1, global::OpenRouter.ChatFileAnnotationFileContentItemVariant2>> Content { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hash")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Hash { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatFileAnnotationFile" /> class.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="hash"></param>
        /// <param name="name"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatFileAnnotationFile(
            global::System.Collections.Generic.IList<global::OpenRouter.OneOf<global::OpenRouter.ChatFileAnnotationFileContentItemVariant1, global::OpenRouter.ChatFileAnnotationFileContentItemVariant2>> content,
            string hash,
            string? name)
        {
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.Hash = hash ?? throw new global::System.ArgumentNullException(nameof(hash));
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatFileAnnotationFile" /> class.
        /// </summary>
        public ChatFileAnnotationFile()
        {
        }

    }
}