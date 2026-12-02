#nullable enable

namespace OpenRouter
{
    public partial interface IGuardrailPoliciesClient
    {
        /// <summary>
        /// Restore a member to a SCIM group policy<br/>
        /// Remove a member's opt-out for one policy type, so the member receives their groups' policy again right away. The member must be in the mapping's group and the mapping must set a policy of that type. Requires `scim:view`, `guardrails:view` and `guardrails:update`. This is an Enterprise private beta feature: it returns 404 unless OpenRouter has enabled SCIM group guardrail policies for the organization. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <param name="userId"></param>
        /// <param name="policyType"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.DeleteScimGroupOptOutResponse> DeleteScimGroupPolicyOptOutAsync(
            global::System.Guid mappingId,
            string userId,
            global::OpenRouter.DeleteScimGroupPolicyOptOutPolicyType policyType,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restore a member to a SCIM group policy<br/>
        /// Remove a member's opt-out for one policy type, so the member receives their groups' policy again right away. The member must be in the mapping's group and the mapping must set a policy of that type. Requires `scim:view`, `guardrails:view` and `guardrails:update`. This is an Enterprise private beta feature: it returns 404 unless OpenRouter has enabled SCIM group guardrail policies for the organization. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <param name="userId"></param>
        /// <param name="policyType"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.DeleteScimGroupOptOutResponse>> DeleteScimGroupPolicyOptOutAsResponseAsync(
            global::System.Guid mappingId,
            string userId,
            global::OpenRouter.DeleteScimGroupPolicyOptOutPolicyType policyType,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}