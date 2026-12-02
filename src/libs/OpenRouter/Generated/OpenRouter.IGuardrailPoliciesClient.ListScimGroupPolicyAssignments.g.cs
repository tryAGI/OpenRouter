#nullable enable

namespace OpenRouter
{
    public partial interface IGuardrailPoliciesClient
    {
        /// <summary>
        /// List SCIM group policy assignments<br/>
        /// List the guardrail policies attached to each SCIM group mapping in the organization. Requires `scim:view` and `guardrails:view`. This is an Enterprise private beta feature: it returns 404 unless OpenRouter has enabled SCIM group guardrail policies for the organization. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ListScimGroupPolicyAssignmentsResponse> ListScimGroupPolicyAssignmentsAsync(
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List SCIM group policy assignments<br/>
        /// List the guardrail policies attached to each SCIM group mapping in the organization. Requires `scim:view` and `guardrails:view`. This is an Enterprise private beta feature: it returns 404 unless OpenRouter has enabled SCIM group guardrail policies for the organization. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ListScimGroupPolicyAssignmentsResponse>> ListScimGroupPolicyAssignmentsAsResponseAsync(
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}