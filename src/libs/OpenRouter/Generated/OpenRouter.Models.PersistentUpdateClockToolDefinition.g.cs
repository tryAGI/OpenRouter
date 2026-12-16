
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Hosted clock tool added when switching to persistent reasoning mid-session.<br/>
    /// Example: {"type":"clock"}
    /// </summary>
    public sealed partial class PersistentUpdateClockToolDefinition
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.PersistentUpdateClockToolDefinitionTypeJsonConverter))]
        public global::OpenRouter.PersistentUpdateClockToolDefinitionType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentUpdateClockToolDefinition" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistentUpdateClockToolDefinition(
            global::OpenRouter.PersistentUpdateClockToolDefinitionType type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentUpdateClockToolDefinition" /> class.
        /// </summary>
        public PersistentUpdateClockToolDefinition()
        {
        }

    }
}