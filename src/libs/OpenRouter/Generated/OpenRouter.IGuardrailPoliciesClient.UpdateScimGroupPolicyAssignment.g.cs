#nullable enable

namespace OpenRouter
{
    public partial interface IGuardrailPoliciesClient
    {
        /// <summary>
        /// Update a SCIM group policy assignment<br/>
        /// Attach or remove guardrail policies on one SCIM group mapping, then update its members' policies. Every type in the request is applied, or none is. Requires `scim:view`, `guardrails:view` and `guardrails:update`. This is an Enterprise private beta feature: it returns 404 unless OpenRouter has enabled SCIM group guardrail policies for the organization. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ScimGroupPolicyAssignmentResponse> UpdateScimGroupPolicyAssignmentAsync(
            global::System.Guid mappingId,

            global::OpenRouter.UpdateScimGroupPolicyAssignmentRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a SCIM group policy assignment<br/>
        /// Attach or remove guardrail policies on one SCIM group mapping, then update its members' policies. Every type in the request is applied, or none is. Requires `scim:view`, `guardrails:view` and `guardrails:update`. This is an Enterprise private beta feature: it returns 404 unless OpenRouter has enabled SCIM group guardrail policies for the organization. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ScimGroupPolicyAssignmentResponse>> UpdateScimGroupPolicyAssignmentAsResponseAsync(
            global::System.Guid mappingId,

            global::OpenRouter.UpdateScimGroupPolicyAssignmentRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a SCIM group policy assignment<br/>
        /// Attach or remove guardrail policies on one SCIM group mapping, then update its members' policies. Every type in the request is applied, or none is. Requires `scim:view`, `guardrails:view` and `guardrails:update`. This is an Enterprise private beta feature: it returns 404 unless OpenRouter has enabled SCIM group guardrail policies for the organization. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <param name="budget"></param>
        /// <param name="modelAvailability"></param>
        /// <param name="moderation"></param>
        /// <param name="rateLimit"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ScimGroupPolicyAssignmentResponse> UpdateScimGroupPolicyAssignmentAsync(
            global::System.Guid mappingId,
            global::System.Guid? budget = default,
            global::System.Guid? modelAvailability = default,
            global::System.Guid? moderation = default,
            global::System.Guid? rateLimit = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}