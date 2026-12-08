#nullable enable

namespace OpenRouter
{
    public partial interface IAnalyticsClient
    {
        /// <summary>
        /// Query analytics data<br/>
        /// Execute an analytics query with specified metrics, dimensions, filters, and time range. Custom access requires an organization-scoped key with `analytics:read`; grouping or filtering by `api_key_id` or `api_key_tag` also requires `api_keys:read`, and by `user` requires `org_members:read` for organization accounts. Key hash filters resolve only non-deleted ordinary keys. Workspace-scoped keys with base Read Only or Read Write access can query only their own workspace: a `workspace` filter naming another workspace is refused, legacy rows with no workspace are excluded (including for the default workspace), and possible-cache metrics such as `possible_cached_tokens` return 400. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.QueryAnalyticsResponse> QueryAnalyticsAsync(

            global::OpenRouter.QueryAnalyticsRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query analytics data<br/>
        /// Execute an analytics query with specified metrics, dimensions, filters, and time range. Custom access requires an organization-scoped key with `analytics:read`; grouping or filtering by `api_key_id` or `api_key_tag` also requires `api_keys:read`, and by `user` requires `org_members:read` for organization accounts. Key hash filters resolve only non-deleted ordinary keys. Workspace-scoped keys with base Read Only or Read Write access can query only their own workspace: a `workspace` filter naming another workspace is refused, legacy rows with no workspace are excluded (including for the default workspace), and possible-cache metrics such as `possible_cached_tokens` return 400. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.QueryAnalyticsResponse>> QueryAnalyticsAsResponseAsync(

            global::OpenRouter.QueryAnalyticsRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query analytics data<br/>
        /// Execute an analytics query with specified metrics, dimensions, filters, and time range. Custom access requires an organization-scoped key with `analytics:read`; grouping or filtering by `api_key_id` or `api_key_tag` also requires `api_keys:read`, and by `user` requires `org_members:read` for organization accounts. Key hash filters resolve only non-deleted ordinary keys. Workspace-scoped keys with base Read Only or Read Write access can query only their own workspace: a `workspace` filter naming another workspace is refused, legacy rows with no workspace are excluded (including for the default workspace), and possible-cache metrics such as `possible_cached_tokens` return 400. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="apiKeyTagKey">
        /// Tag key to group by when `dimensions` includes `api_key_tag`, e.g. `team`. Each API key has at most one value per tag key, so groups do not overlap: keys with the tag group under its value, and keys with the tag but no value under the key name. Keys without the tag are left out of the results. Without this field, each `key:value` tag is its own group and a key with several tags counts toward each.<br/>
        /// Example: team
        /// </param>
        /// <param name="classifierDimensions">
        /// Group results by custom classifier tags, breaking down metrics by the specified dimension values. Requires an active classifier on the workspace.
        /// </param>
        /// <param name="classifierFilters">
        /// Filter results to generations with specific classifier tag values. Can be combined with classifier_dimensions (must use the same classifier_id) or used independently with standard dimensions.
        /// </param>
        /// <param name="dimensions"></param>
        /// <param name="filters"></param>
        /// <param name="granularity">
        /// Time granularity<br/>
        /// Example: day
        /// </param>
        /// <param name="groupLimit">
        /// Maximum rows per distinct combination of dimensions. When omitted on time-series queries (granularity + dimensions), auto-computed to avoid truncating time windows. Explicit values override the default and may truncate time buckets if set lower than the number of buckets in the range. Ignored when no dimensions are specified.<br/>
        /// Example: 100
        /// </param>
        /// <param name="limit">
        /// Maximum total rows returned. Defaults to 1000. On time-series queries with dimensions and no explicit group_limit, the server may raise this to accommodate the expected number of unique time-bucket/dimension combinations.
        /// </param>
        /// <param name="metrics"></param>
        /// <param name="orderBy"></param>
        /// <param name="timeRange"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.QueryAnalyticsResponse> QueryAnalyticsAsync(
            global::System.Collections.Generic.IList<string> metrics,
            string? apiKeyTagKey = default,
            global::OpenRouter.QueryAnalyticsRequestClassifierDimensions? classifierDimensions = default,
            global::OpenRouter.QueryAnalyticsRequestClassifierFilters? classifierFilters = default,
            global::System.Collections.Generic.IList<string>? dimensions = default,
            global::System.Collections.Generic.IList<global::OpenRouter.Filter>? filters = default,
            string? granularity = default,
            int? groupLimit = default,
            int? limit = default,
            global::OpenRouter.QueryAnalyticsRequestOrderBy? orderBy = default,
            global::OpenRouter.QueryAnalyticsRequestTimeRange? timeRange = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}