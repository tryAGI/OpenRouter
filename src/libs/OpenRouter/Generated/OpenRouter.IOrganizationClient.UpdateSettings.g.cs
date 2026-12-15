#nullable enable

namespace OpenRouter
{
    public partial interface IOrganizationClient
    {
        /// <summary>
        /// Update organization settings<br/>
        /// Update the settings of the organization associated with the authenticated management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.UpdateOrganizationSettingsResponse> UpdateSettingsAsync(

            global::OpenRouter.UpdateOrganizationSettingsRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update organization settings<br/>
        /// Update the settings of the organization associated with the authenticated management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.UpdateOrganizationSettingsResponse>> UpdateSettingsAsResponseAsync(

            global::OpenRouter.UpdateOrganizationSettingsRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update organization settings<br/>
        /// Update the settings of the organization associated with the authenticated management key. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="apiKeyTagPolicy">
        /// Rules for the tags on every API key in the organization. Each workspace's own rules apply on top. Present only when the management key can view organization settings. Replaced as a whole: send every field. A policy that some workspace could not meet returns 400.<br/>
        /// Example: {"is_admin_defined_keys_only":false,"is_tags_required_on_new_keys":true,"required_tag_keys":["team"]}
        /// </param>
        /// <param name="isFilteredModelCatalogEnabled">
        /// When true, the signed-in dashboard lists only the models the organization can use. `GET /api/v1/models` called with an API key always returns only the models that key can use, whatever this setting says; anonymous requests receive the public catalog.<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.UpdateOrganizationSettingsResponse> UpdateSettingsAsync(
            global::OpenRouter.ApiKeyTagPolicyRequest? apiKeyTagPolicy = default,
            bool? isFilteredModelCatalogEnabled = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}