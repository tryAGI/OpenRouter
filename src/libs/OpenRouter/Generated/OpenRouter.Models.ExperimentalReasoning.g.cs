
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Responses-only persistent reasoning. Replay all output items in order, including encrypted reasoning.<br/>
    /// Example: {"persistent":{"deadline":"24h"}}
    /// </summary>
    public sealed partial class ExperimentalReasoning
    {
        /// <summary>
        /// Let GPT-6.3 Astra manage its time until the deadline. Requires the hosted clock instead of reasoning effort.<br/>
        /// Example: {"deadline":"24h"}
        /// </summary>
        /// <example>{"deadline":"24h"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("persistent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.PersistentReasoning Persistent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExperimentalReasoning" /> class.
        /// </summary>
        /// <param name="persistent">
        /// Let GPT-6.3 Astra manage its time until the deadline. Requires the hosted clock instead of reasoning effort.<br/>
        /// Example: {"deadline":"24h"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExperimentalReasoning(
            global::OpenRouter.PersistentReasoning persistent)
        {
            this.Persistent = persistent ?? throw new global::System.ArgumentNullException(nameof(persistent));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExperimentalReasoning" /> class.
        /// </summary>
        public ExperimentalReasoning()
        {
        }

    }
}