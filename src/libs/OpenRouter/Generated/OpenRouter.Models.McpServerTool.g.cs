
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// MCP (Model Context Protocol) tool configuration<br/>
    /// Example: {"server_label":"my-server","server_url":"https://example.com/mcp","type":"mcp"}
    /// </summary>
    public sealed partial class McpServerTool
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_tools")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, global::OpenRouter.McpServerToolAllowedTools>))]
        public global::OpenRouter.AnyOf<global::System.Collections.Generic.IList<string>, global::OpenRouter.McpServerToolAllowedTools>? AllowedTools { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authorization")]
        public string? Authorization { get; set; }

        /// <summary>
        /// ID (a UUID) of an MCP connection stored in the caller's workspace, used instead of server_url, authorization and headers. OpenRouter reaches the connection's server with its stored credential, which never leaves OpenRouter's vault. Needs deferred_tools. Not yet available: a request naming one is refused until stored connections are enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connection_id")]
        public string? ConnectionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connector_id")]
        public string? ConnectorId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("require_approval")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<global::OpenRouter.McpServerToolRequireApprovalVariant1, global::OpenRouter.McpServerToolRequireApprovalVariant2?, global::OpenRouter.McpServerToolRequireApprovalVariant3?>))]
        public global::OpenRouter.AnyOf<global::OpenRouter.McpServerToolRequireApprovalVariant1, global::OpenRouter.McpServerToolRequireApprovalVariant2?, global::OpenRouter.McpServerToolRequireApprovalVariant3?>? RequireApproval { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("server_description")]
        public string? ServerDescription { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("server_label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServerLabel { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("server_url")]
        public string? ServerUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.McpServerToolTypeJsonConverter))]
        public global::OpenRouter.McpServerToolType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="McpServerTool" /> class.
        /// </summary>
        /// <param name="serverLabel"></param>
        /// <param name="allowedTools"></param>
        /// <param name="authorization"></param>
        /// <param name="connectionId">
        /// ID (a UUID) of an MCP connection stored in the caller's workspace, used instead of server_url, authorization and headers. OpenRouter reaches the connection's server with its stored credential, which never leaves OpenRouter's vault. Needs deferred_tools. Not yet available: a request naming one is refused until stored connections are enabled.
        /// </param>
        /// <param name="connectorId"></param>
        /// <param name="headers"></param>
        /// <param name="requireApproval"></param>
        /// <param name="serverDescription"></param>
        /// <param name="serverUrl"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public McpServerTool(
            string serverLabel,
            global::OpenRouter.AnyOf<global::System.Collections.Generic.IList<string>, global::OpenRouter.McpServerToolAllowedTools>? allowedTools,
            string? authorization,
            string? connectionId,
            string? connectorId,
            global::System.Collections.Generic.Dictionary<string, string>? headers,
            global::OpenRouter.AnyOf<global::OpenRouter.McpServerToolRequireApprovalVariant1, global::OpenRouter.McpServerToolRequireApprovalVariant2?, global::OpenRouter.McpServerToolRequireApprovalVariant3?>? requireApproval,
            string? serverDescription,
            string? serverUrl,
            global::OpenRouter.McpServerToolType type)
        {
            this.AllowedTools = allowedTools;
            this.Authorization = authorization;
            this.ConnectionId = connectionId;
            this.ConnectorId = connectorId;
            this.Headers = headers;
            this.RequireApproval = requireApproval;
            this.ServerDescription = serverDescription;
            this.ServerLabel = serverLabel ?? throw new global::System.ArgumentNullException(nameof(serverLabel));
            this.ServerUrl = serverUrl;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="McpServerTool" /> class.
        /// </summary>
        public McpServerTool()
        {
        }

    }
}