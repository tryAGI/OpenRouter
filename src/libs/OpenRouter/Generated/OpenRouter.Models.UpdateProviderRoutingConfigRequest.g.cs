
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateProviderRoutingConfigRequest
    {
        /// <summary>
        /// Ordered default provider list and optional traffic splits. Each list holds at most 8 routes (counting every split member), and split shares must total 100. Omit to keep the current value. Send null to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default")]
        public global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant1, global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant2>>? Default { get; set; }

        /// <summary>
        /// Per-model provider lists keyed by model permaslug. Each list holds at most 8 routes (counting every split member), and split shares must total 100. Replaces the entire models map when sent. Omit to keep the current value. Send null to clear all per-model lists.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.UpdateProviderRoutingConfigRequestModelVariant1, global::OpenRouter.UpdateProviderRoutingConfigRequestModelVariant2>>>? Models { get; set; }

        /// <summary>
        /// Rules for client routing overrides. Replaces the entire request_overrides object when sent. Omit to keep the current value. Send null to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_overrides")]
        public global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverrides? RequestOverrides { get; set; }

        /// <summary>
        /// Optional concurrency timestamp from a prior read. When sent, the update returns 409 Conflict if the stored configuration changed.<br/>
        /// Example: 2026-04-02T15:30:00.000Z
        /// </summary>
        /// <example>2026-04-02T15:30:00.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequest" /> class.
        /// </summary>
        /// <param name="default">
        /// Ordered default provider list and optional traffic splits. Each list holds at most 8 routes (counting every split member), and split shares must total 100. Omit to keep the current value. Send null to clear.
        /// </param>
        /// <param name="models">
        /// Per-model provider lists keyed by model permaslug. Each list holds at most 8 routes (counting every split member), and split shares must total 100. Replaces the entire models map when sent. Omit to keep the current value. Send null to clear all per-model lists.
        /// </param>
        /// <param name="requestOverrides">
        /// Rules for client routing overrides. Replaces the entire request_overrides object when sent. Omit to keep the current value. Send null to clear.
        /// </param>
        /// <param name="updatedAt">
        /// Optional concurrency timestamp from a prior read. When sent, the update returns 409 Conflict if the stored configuration changed.<br/>
        /// Example: 2026-04-02T15:30:00.000Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProviderRoutingConfigRequest(
            global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant1, global::OpenRouter.UpdateProviderRoutingConfigRequestDefaultItemVariant2>>? @default,
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.UpdateProviderRoutingConfigRequestModelVariant1, global::OpenRouter.UpdateProviderRoutingConfigRequestModelVariant2>>>? models,
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverrides? requestOverrides,
            global::System.DateTime? updatedAt)
        {
            this.Default = @default;
            this.Models = models;
            this.RequestOverrides = requestOverrides;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProviderRoutingConfigRequest" /> class.
        /// </summary>
        public UpdateProviderRoutingConfigRequest()
        {
        }

    }
}