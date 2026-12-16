
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Append after a tool result to renew the active turn for another 24 hours.<br/>
    /// Example: {"reasoning":{"experimental":{"persistent":{"deadline":"24h"}}},"type":"configuration_update"}
    /// </summary>
    public sealed partial class PersistentConfigurationUpdateItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Renew the deadline without changing the preceding conversation.<br/>
        /// Example: {"experimental":{"persistent":{"deadline":"24h"}}}
        /// </summary>
        /// <example>{"experimental":{"persistent":{"deadline":"24h"}}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.PersistentReasoningUpdate Reasoning { get; set; }

        /// <summary>
        /// Tool changes applied with a mid-session switch to persistent reasoning.<br/>
        /// Example: {"add":[{"definition":{"type":"clock"}}]}
        /// </summary>
        /// <example>{"add":[{"definition":{"type":"clock"}}]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::OpenRouter.PersistentConfigurationUpdateTools? Tools { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.PersistentConfigurationUpdateItemTypeJsonConverter))]
        public global::OpenRouter.PersistentConfigurationUpdateItemType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentConfigurationUpdateItem" /> class.
        /// </summary>
        /// <param name="reasoning">
        /// Renew the deadline without changing the preceding conversation.<br/>
        /// Example: {"experimental":{"persistent":{"deadline":"24h"}}}
        /// </param>
        /// <param name="id"></param>
        /// <param name="tools">
        /// Tool changes applied with a mid-session switch to persistent reasoning.<br/>
        /// Example: {"add":[{"definition":{"type":"clock"}}]}
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistentConfigurationUpdateItem(
            global::OpenRouter.PersistentReasoningUpdate reasoning,
            string? id,
            global::OpenRouter.PersistentConfigurationUpdateTools? tools,
            global::OpenRouter.PersistentConfigurationUpdateItemType type)
        {
            this.Id = id;
            this.Reasoning = reasoning ?? throw new global::System.ArgumentNullException(nameof(reasoning));
            this.Tools = tools;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentConfigurationUpdateItem" /> class.
        /// </summary>
        public PersistentConfigurationUpdateItem()
        {
        }

    }
}