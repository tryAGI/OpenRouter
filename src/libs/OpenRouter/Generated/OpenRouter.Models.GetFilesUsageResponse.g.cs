
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"limit_bytes":10737418240,"used_bytes":1048576,"workspace":{"file_bytes":1024000,"session_bytes":24576,"workspace_id":"11111111-1111-4111-8111-111111111111"}}
    /// </summary>
    public sealed partial class GetFilesUsageResponse
    {
        /// <summary>
        /// Entity storage cap in bytes; `null` when the entity has no cap.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit_bytes")]
        public int? LimitBytes { get; set; }

        /// <summary>
        /// Bytes stored across every workspace of the entity.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("used_bytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int UsedBytes { get; set; }

        /// <summary>
        /// Usage of the authorized workspace only; other workspaces are not disclosed. Uploads still in flight are not counted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.GetFilesUsageResponseWorkspace Workspace { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetFilesUsageResponse" /> class.
        /// </summary>
        /// <param name="usedBytes">
        /// Bytes stored across every workspace of the entity.
        /// </param>
        /// <param name="workspace">
        /// Usage of the authorized workspace only; other workspaces are not disclosed. Uploads still in flight are not counted.
        /// </param>
        /// <param name="limitBytes">
        /// Entity storage cap in bytes; `null` when the entity has no cap.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetFilesUsageResponse(
            int usedBytes,
            global::OpenRouter.GetFilesUsageResponseWorkspace workspace,
            int? limitBytes)
        {
            this.LimitBytes = limitBytes;
            this.UsedBytes = usedBytes;
            this.Workspace = workspace ?? throw new global::System.ArgumentNullException(nameof(workspace));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetFilesUsageResponse" /> class.
        /// </summary>
        public GetFilesUsageResponse()
        {
        }

    }
}