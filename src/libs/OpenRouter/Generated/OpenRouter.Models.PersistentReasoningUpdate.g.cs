
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Renew the deadline without changing the preceding conversation.<br/>
    /// Example: {"experimental":{"persistent":{"deadline":"24h"}}}
    /// </summary>
    public sealed partial class PersistentReasoningUpdate
    {
        /// <summary>
        /// Responses-only persistent reasoning. Replay all output items in order, including encrypted reasoning.<br/>
        /// Example: {"persistent":{"deadline":"24h"}}
        /// </summary>
        /// <example>{"persistent":{"deadline":"24h"}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("experimental")]
        public global::OpenRouter.ExperimentalReasoning? Experimental { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentReasoningUpdate" /> class.
        /// </summary>
        /// <param name="experimental">
        /// Responses-only persistent reasoning. Replay all output items in order, including encrypted reasoning.<br/>
        /// Example: {"persistent":{"deadline":"24h"}}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistentReasoningUpdate(
            global::OpenRouter.ExperimentalReasoning? experimental)
        {
            this.Experimental = experimental;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistentReasoningUpdate" /> class.
        /// </summary>
        public PersistentReasoningUpdate()
        {
        }

    }
}