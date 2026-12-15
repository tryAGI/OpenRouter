
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"deleted":true,"removed_from_key_count":3}
    /// </summary>
    public sealed partial class DeleteApiKeyTagResponse
    {
        /// <summary>
        /// Confirmation that the tag key was deleted<br/>
        /// Example: true
        /// </summary>
        /// <default>true</default>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted")]
        public bool Deleted { get; set; } = true;

        /// <summary>
        /// How many API keys carried the tag key and had it removed<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("removed_from_key_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int RemovedFromKeyCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteApiKeyTagResponse" /> class.
        /// </summary>
        /// <param name="removedFromKeyCount">
        /// How many API keys carried the tag key and had it removed<br/>
        /// Example: 3
        /// </param>
        /// <param name="deleted">
        /// Confirmation that the tag key was deleted<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteApiKeyTagResponse(
            int removedFromKeyCount,
            bool deleted = true)
        {
            this.Deleted = deleted;
            this.RemovedFromKeyCount = removedFromKeyCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteApiKeyTagResponse" /> class.
        /// </summary>
        public DeleteApiKeyTagResponse()
        {
        }

        /// <summary>
        /// Creates a new <see cref="DeleteApiKeyTagResponse"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static DeleteApiKeyTagResponse FromRemovedFromKeyCount(int removedFromKeyCount)
        {
            return new DeleteApiKeyTagResponse
            {
                RemovedFromKeyCount = removedFromKeyCount,
            };
        }

    }
}