
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Tool changes applied with a mid-session switch to persistent reasoning.<br/>
    /// Example: {"add":[{"definition":{"type":"clock"}}]}
    /// </summary>
    public sealed partial class PersistentConfigurationUpdateTools
    {
        /// <summary>
        /// Tools added from this point in the conversation onward.<br/>
        /// Example: [{"definition":{"type":"clock"}}]
        /// </summary>
        /// <example>[{"definition":{"type":"clock"}}]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("add")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.PersistentUpdateAddedTool> Add { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentConfigurationUpdateTools" /> class.
        /// </summary>
        /// <param name="add">
        /// Tools added from this point in the conversation onward.<br/>
        /// Example: [{"definition":{"type":"clock"}}]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistentConfigurationUpdateTools(
            global::System.Collections.Generic.IList<global::OpenRouter.PersistentUpdateAddedTool> add)
        {
            this.Add = add ?? throw new global::System.ArgumentNullException(nameof(add));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentConfigurationUpdateTools" /> class.
        /// </summary>
        public PersistentConfigurationUpdateTools()
        {
        }

    }
}