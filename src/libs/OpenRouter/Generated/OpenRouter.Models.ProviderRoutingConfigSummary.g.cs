
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderRoutingConfigSummary
    {
        /// <summary>
        /// ISO 8601 timestamp when the API created the configuration.<br/>
        /// Example: 2026-04-01T12:00:00.000Z
        /// </summary>
        /// <example>2026-04-01T12:00:00.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Ordered default provider list and optional traffic splits used when no per-model list matches. Null when unset. Split shares must total 100, and every split member counts toward the 8-route limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default")]
        public global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.ProviderRoutingConfigSummaryDefaultItemVariant1, global::OpenRouter.ProviderRoutingConfigSummaryDefaultItemVariant2>>? Default { get; set; }

        /// <summary>
        /// Unique identifier of the routing configuration<br/>
        /// Example: 7f1d9c6a-8c34-4a5b-9e8e-1f6d0b4e2a11
        /// </summary>
        /// <example>7f1d9c6a-8c34-4a5b-9e8e-1f6d0b4e2a11</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// Per-model provider lists keyed by model permaslug. Empty object when unset. Each list holds at most 8 routes (counting every split member), and split shares must total 100.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.ProviderRoutingConfigSummaryModelVariant1, global::OpenRouter.ProviderRoutingConfigSummaryModelVariant2>>> Models { get; set; }

        /// <summary>
        /// Rules for client routing overrides (such as provider.order or provider.only) that allow, ignore, or reject each field. Null when unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_overrides")]
        public global::OpenRouter.ProviderRoutingConfigSummaryRequestOverrides? RequestOverrides { get; set; }

        /// <summary>
        /// ISO 8601 timestamp of the last update. Send this value as updated_at on PATCH or DELETE to enforce optimistic concurrency.<br/>
        /// Example: 2026-04-02T15:30:00.000Z
        /// </summary>
        /// <example>2026-04-02T15:30:00.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Workspace ID for this routing configuration<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </summary>
        /// <example>550e8400-e29b-41d4-a716-446655440000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigSummary" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// ISO 8601 timestamp when the API created the configuration.<br/>
        /// Example: 2026-04-01T12:00:00.000Z
        /// </param>
        /// <param name="id">
        /// Unique identifier of the routing configuration<br/>
        /// Example: 7f1d9c6a-8c34-4a5b-9e8e-1f6d0b4e2a11
        /// </param>
        /// <param name="models">
        /// Per-model provider lists keyed by model permaslug. Empty object when unset. Each list holds at most 8 routes (counting every split member), and split shares must total 100.
        /// </param>
        /// <param name="updatedAt">
        /// ISO 8601 timestamp of the last update. Send this value as updated_at on PATCH or DELETE to enforce optimistic concurrency.<br/>
        /// Example: 2026-04-02T15:30:00.000Z
        /// </param>
        /// <param name="workspaceId">
        /// Workspace ID for this routing configuration<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="default">
        /// Ordered default provider list and optional traffic splits used when no per-model list matches. Null when unset. Split shares must total 100, and every split member counts toward the 8-route limit.
        /// </param>
        /// <param name="requestOverrides">
        /// Rules for client routing overrides (such as provider.order or provider.only) that allow, ignore, or reject each field. Null when unset.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderRoutingConfigSummary(
            global::System.DateTime createdAt,
            global::System.Guid id,
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.ProviderRoutingConfigSummaryModelVariant1, global::OpenRouter.ProviderRoutingConfigSummaryModelVariant2>>> models,
            global::System.DateTime updatedAt,
            global::System.Guid workspaceId,
            global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.ProviderRoutingConfigSummaryDefaultItemVariant1, global::OpenRouter.ProviderRoutingConfigSummaryDefaultItemVariant2>>? @default,
            global::OpenRouter.ProviderRoutingConfigSummaryRequestOverrides? requestOverrides)
        {
            this.CreatedAt = createdAt;
            this.Default = @default;
            this.Id = id;
            this.Models = models ?? throw new global::System.ArgumentNullException(nameof(models));
            this.RequestOverrides = requestOverrides;
            this.UpdatedAt = updatedAt;
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderRoutingConfigSummary" /> class.
        /// </summary>
        public ProviderRoutingConfigSummary()
        {
        }

    }
}