
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Encrypted provider state for continuing an edit of a generated image, such as OpenAI gpt-image `encrypted_edit_state` or the Gemini image `thoughtSignature`.<br/>
    /// Example: {"data":"gAAAAABo...","format":"openai-images-v1","id":"6e9cd392-c86f-4fa9-92b4-b415e67cdb2a","type":"image_edit.encrypted"}
    /// </summary>
    public sealed partial class ImageEditDetail
    {
        /// <summary>
        /// Opaque provider state. Pass it back unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Data { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ImageEditDetailFormatJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ImageEditDetailFormat Format { get; set; }

        /// <summary>
        /// Provider identifier of the generation the state belongs to, when it returns one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ImageEditDetailTypeJsonConverter))]
        public global::OpenRouter.ImageEditDetailType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageEditDetail" /> class.
        /// </summary>
        /// <param name="data">
        /// Opaque provider state. Pass it back unchanged.
        /// </param>
        /// <param name="format"></param>
        /// <param name="id">
        /// Provider identifier of the generation the state belongs to, when it returns one.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageEditDetail(
            string data,
            global::OpenRouter.ImageEditDetailFormat format,
            string? id,
            global::OpenRouter.ImageEditDetailType type)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.Format = format;
            this.Id = id;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageEditDetail" /> class.
        /// </summary>
        public ImageEditDetail()
        {
        }

    }
}