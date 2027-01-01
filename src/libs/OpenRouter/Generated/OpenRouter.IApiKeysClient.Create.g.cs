#nullable enable

namespace OpenRouter
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// Create a new API key<br/>
        /// Create a new API key in the workspace given by `workspace_id`. For an organization, omit `creator_user_id` or set it to null to create a workspace-owned key that no individual member owns, or set it to a member's user ID to create a key owned by that member. The plaintext `key` is returned only in this response. Treat it as a write-only, sensitive value; it cannot be retrieved later. Authenticate with a [management key](/docs/guides/overview/auth/management-api-keys). The optional `external` object associates the key with a partner-defined user and lookup key.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.CreateKeysResponse> CreateAsync(

            global::OpenRouter.CreateKeysRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new API key<br/>
        /// Create a new API key in the workspace given by `workspace_id`. For an organization, omit `creator_user_id` or set it to null to create a workspace-owned key that no individual member owns, or set it to a member's user ID to create a key owned by that member. The plaintext `key` is returned only in this response. Treat it as a write-only, sensitive value; it cannot be retrieved later. Authenticate with a [management key](/docs/guides/overview/auth/management-api-keys). The optional `external` object associates the key with a partner-defined user and lookup key.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.CreateKeysResponse>> CreateAsResponseAsync(

            global::OpenRouter.CreateKeysRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new API key<br/>
        /// Create a new API key in the workspace given by `workspace_id`. For an organization, omit `creator_user_id` or set it to null to create a workspace-owned key that no individual member owns, or set it to a member's user ID to create a key owned by that member. The plaintext `key` is returned only in this response. Treat it as a write-only, sensitive value; it cannot be retrieved later. Authenticate with a [management key](/docs/guides/overview/auth/management-api-keys). The optional `external` object associates the key with a partner-defined user and lookup key.
        /// </summary>
        /// <param name="allowedIps">
        /// IP allowlist for this key. Send null or an empty array to create the key without an IP restriction of its own. Do not include protected health information (PHI) or other sensitive personal data in labels.<br/>
        /// Example: [{"label":"Production","value":"203.0.113.0/24"}]
        /// </param>
        /// <param name="creatorUserId">
        /// Optional user ID of the organization member who owns the key. Omit it or set it to null to create a workspace-owned key that belongs to the workspace instead of a member. The member must belong to the organization, and a workspace-scoped management key may only name a member of its own workspace.<br/>
        /// Example: user_2dHFtVWx2n56w6HkM0000000000
        /// </param>
        /// <param name="expiresAt">
        /// Optional ISO 8601 UTC expiration timestamp. Must include seconds (YYYY-MM-DDTHH:MM:SSZ; fractional seconds allowed); minute-precision timestamps are rejected.<br/>
        /// Example: 2027-12-31T23:59:59Z
        /// </param>
        /// <param name="external">
        /// Optional partner-defined identity associated with the created API key.
        /// </param>
        /// <param name="includeByokInLimit">
        /// Whether external BYOK usage counts toward this key's limit. When false, only credit usage is checked against `limit`.<br/>
        /// Example: true
        /// </param>
        /// <param name="limit">
        /// Optional spending limit for the API key in USD. Must be 0, or at least 0.000001 and less than 1000000.<br/>
        /// Example: 50
        /// </param>
        /// <param name="limitReset">
        /// Type of limit reset for the API key (daily, weekly, monthly, or null for no reset). Resets happen automatically at midnight UTC, and weeks are Monday through Sunday.<br/>
        /// Example: monthly
        /// </param>
        /// <param name="name">
        /// Name for the new API key<br/>
        /// Example: My New API Key
        /// </param>
        /// <param name="tags">
        /// Custom key-value tags for the API key (at most 5, each tag key at most once). Keys are 1-32 characters of letters, numbers, spaces and - _ . /; the optional value is 1-64 characters and may also contain ':'. Matching is case-insensitive. Your plan limits how many distinct tag keys your account uses and how many distinct values each key has.<br/>
        /// Example: [{"key":"team","value":"billing"}, {"key":"beta"}]
        /// </param>
        /// <param name="workspaceId">
        /// The workspace to create the API key in. Defaults to the default workspace for an organization-scoped management key, or to the management key's own workspace for a workspace-scoped one, which cannot create keys elsewhere.<br/>
        /// Example: 0df9e665-d932-5740-b2c7-b52af166bc11
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.CreateKeysResponse> CreateAsync(
            string name,
            global::System.Collections.Generic.IList<global::OpenRouter.CreateKeysRequestAllowedIp>? allowedIps = default,
            string? creatorUserId = default,
            global::System.DateTime? expiresAt = default,
            global::OpenRouter.CreateKeysRequestExternal? external = default,
            bool? includeByokInLimit = default,
            double? limit = default,
            global::OpenRouter.CreateKeysRequestLimitReset? limitReset = default,
            global::System.Collections.Generic.IList<global::OpenRouter.CreateKeysRequestTag>? tags = default,
            global::System.Guid? workspaceId = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}