
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InternIconUploadResponseIcon
    {
        /// <summary>
        /// SHA-256 hex digest of the stored image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sha256")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Sha256 { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InternIconUploadResponseIcon" /> class.
        /// </summary>
        /// <param name="sha256">
        /// SHA-256 hex digest of the stored image.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InternIconUploadResponseIcon(
            string sha256)
        {
            this.Sha256 = sha256 ?? throw new global::System.ArgumentNullException(nameof(sha256));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InternIconUploadResponseIcon" /> class.
        /// </summary>
        public InternIconUploadResponseIcon()
        {
        }

    }
}