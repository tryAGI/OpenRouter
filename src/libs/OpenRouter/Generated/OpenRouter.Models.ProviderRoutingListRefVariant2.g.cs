
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingListRefVariant2
    {
        /// <summary>
        /// Model permaslug key in the models map<br/>
        /// Example: openai/gpt-4o-2024-08-06
        /// </summary>
        /// <example>openai/gpt-4o-2024-08-06</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// Per-model provider list
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("level")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ProviderRoutingListRefVariant2LevelJsonConverter))]
        public global::OpenRouter.ProviderRoutingListRefVariant2Level Level { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingListRefVariant2" /> class.
        /// </summary>
        /// <param name="key">
        /// Model permaslug key in the models map<br/>
        /// Example: openai/gpt-4o-2024-08-06
        /// </param>
        /// <param name="level">
        /// Per-model provider list
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingListRefVariant2(
            string key,
            global::OpenRouter.ProviderRoutingListRefVariant2Level level)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Level = level;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingListRefVariant2" /> class.
        /// </summary>
        public ProviderRoutingListRefVariant2()
        {
        }

    }
}