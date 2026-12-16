
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Tool added by a persistent reasoning configuration update.<br/>
    /// Example: {"definition":{"type":"clock"}}
    /// </summary>
    public sealed partial class PersistentUpdateAddedTool
    {
        /// <summary>
        /// Hosted clock tool added when switching to persistent reasoning mid-session.<br/>
        /// Example: {"type":"clock"}
        /// </summary>
        /// <example>{"type":"clock"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("definition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.PersistentUpdateClockToolDefinition Definition { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentUpdateAddedTool" /> class.
        /// </summary>
        /// <param name="definition">
        /// Hosted clock tool added when switching to persistent reasoning mid-session.<br/>
        /// Example: {"type":"clock"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistentUpdateAddedTool(
            global::OpenRouter.PersistentUpdateClockToolDefinition definition)
        {
            this.Definition = definition ?? throw new global::System.ArgumentNullException(nameof(definition));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentUpdateAddedTool" /> class.
        /// </summary>
        public PersistentUpdateAddedTool()
        {
        }

    }
}