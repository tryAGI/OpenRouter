
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Usage of the authorized workspace only; other workspaces are not disclosed. Uploads still in flight are not counted.
    /// </summary>
    public sealed partial class GetFilesUsageResponseWorkspace
    {
        /// <summary>
        /// Bytes held by uploaded and generated files.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_bytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int FileBytes { get; set; }

        /// <summary>
        /// Bytes held by sandbox session storage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_bytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SessionBytes { get; set; }

        /// <summary>
        /// Workspace the bytes belong to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetFilesUsageResponseWorkspace" /> class.
        /// </summary>
        /// <param name="fileBytes">
        /// Bytes held by uploaded and generated files.
        /// </param>
        /// <param name="sessionBytes">
        /// Bytes held by sandbox session storage.
        /// </param>
        /// <param name="workspaceId">
        /// Workspace the bytes belong to.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetFilesUsageResponseWorkspace(
            int fileBytes,
            int sessionBytes,
            string workspaceId)
        {
            this.FileBytes = fileBytes;
            this.SessionBytes = sessionBytes;
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetFilesUsageResponseWorkspace" /> class.
        /// </summary>
        public GetFilesUsageResponseWorkspace()
        {
        }

    }
}