
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A remote MCP server whose tools the model can call. OpenRouter connects to it and runs the calls.<br/>
    /// Example: {"name":"linear","type":"url","url":"https://mcp.linear.app/mcp"}
    /// </summary>
    public sealed partial class MessagesMcpServer
    {
        /// <summary>
        /// OAuth access token sent to the server as a bearer token.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authorization_token")]
        public string? AuthorizationToken { get; set; }

        /// <summary>
        /// ID (a UUID) of an MCP connection stored in the caller's workspace, used instead of url and authorization_token. Needs deferred_tools; without it the request is refused. Not yet available: a request naming one is refused until stored connections are enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connection_id")]
        public string? ConnectionId { get; set; }

        /// <summary>
        /// Name of the MCP server; prefixes its tools.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_configuration")]
        public global::OpenRouter.MessagesMcpServerToolConfiguration? ToolConfiguration { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.MessagesMcpServerTypeJsonConverter))]
        public global::OpenRouter.MessagesMcpServerType Type { get; set; }

        /// <summary>
        /// Streamable HTTP address of the server.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MessagesMcpServer" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the MCP server; prefixes its tools.
        /// </param>
        /// <param name="authorizationToken">
        /// OAuth access token sent to the server as a bearer token.
        /// </param>
        /// <param name="connectionId">
        /// ID (a UUID) of an MCP connection stored in the caller's workspace, used instead of url and authorization_token. Needs deferred_tools; without it the request is refused. Not yet available: a request naming one is refused until stored connections are enabled.
        /// </param>
        /// <param name="toolConfiguration"></param>
        /// <param name="type"></param>
        /// <param name="url">
        /// Streamable HTTP address of the server.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MessagesMcpServer(
            string name,
            string? authorizationToken,
            string? connectionId,
            global::OpenRouter.MessagesMcpServerToolConfiguration? toolConfiguration,
            global::OpenRouter.MessagesMcpServerType type,
            string? url)
        {
            this.AuthorizationToken = authorizationToken;
            this.ConnectionId = connectionId;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ToolConfiguration = toolConfiguration;
            this.Type = type;
            this.Url = url;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MessagesMcpServer" /> class.
        /// </summary>
        public MessagesMcpServer()
        {
        }

    }
}