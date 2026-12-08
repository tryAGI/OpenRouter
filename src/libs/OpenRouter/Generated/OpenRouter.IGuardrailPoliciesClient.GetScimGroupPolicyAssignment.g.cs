#nullable enable

namespace OpenRouter
{
    public partial interface IGuardrailPoliciesClient
    {
        /// <summary>
        /// Get a SCIM group policy assignment<br/>
        /// Get the guardrail policies attached to one SCIM group mapping. For Custom keys, requires `scim:read` and `guardrails:read`. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ScimGroupPolicyAssignmentResponse> GetScimGroupPolicyAssignmentAsync(
            global::System.Guid mappingId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a SCIM group policy assignment<br/>
        /// Get the guardrail policies attached to one SCIM group mapping. For Custom keys, requires `scim:read` and `guardrails:read`. Enterprise private beta feature. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ScimGroupPolicyAssignmentResponse>> GetScimGroupPolicyAssignmentAsResponseAsync(
            global::System.Guid mappingId,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}