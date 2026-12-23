#nullable enable

namespace OpenRouter
{
    public partial interface IGuardrailPoliciesClient
    {
        /// <summary>
        /// Create a capacity policy<br/>
        /// Create a capacity policy in a workspace. Requires capacity policy access, which is included with the Enterprise plan: organizations without access receive 403. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.CapacityGuardrailPolicyResponse> CreateCapacityPolicyAsync(

            global::OpenRouter.CreateCapacityGuardrailPolicyRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a capacity policy<br/>
        /// Create a capacity policy in a workspace. Requires capacity policy access, which is included with the Enterprise plan: organizations without access receive 403. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.CapacityGuardrailPolicyResponse>> CreateCapacityPolicyAsResponseAsync(

            global::OpenRouter.CreateCapacityGuardrailPolicyRequest request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a capacity policy<br/>
        /// Create a capacity policy in a workspace. Requires capacity policy access, which is included with the Enterprise plan: organizations without access receive 403. [Management key](/docs/guides/overview/auth/management-api-keys) required.
        /// </summary>
        /// <param name="apiKeyHashes">
        /// API key hashes<br/>
        /// Example: [c56454edb818d6b14bc0d61c46025f1450b0f4012d12304ab40aacb519fcbc93]
        /// </param>
        /// <param name="config">
        /// Example: {"bucket_by":["member","model"],"limits":[{"limit":100000,"models":"all","unit":"tokens"}]}
        /// </param>
        /// <param name="isWorkspaceDefault">
        /// Make this the workspace default for its policy type. Defaults to `false`.
        /// </param>
        /// <param name="memberIds">
        /// Organization member user IDs<br/>
        /// Example: [user_2abcDEFghiJKLmnoPQRstu]
        /// </param>
        /// <param name="moveExistingAssignments">
        /// When creating a new workspace default, also move the replaced default policy's explicit member and API key assignments onto this policy. Defaults to `false`.
        /// </param>
        /// <param name="name">
        /// Policy name<br/>
        /// Example: Engineering monthly budget
        /// </param>
        /// <param name="optedOutApiKeyHashes">
        /// API keys that should not inherit the policy when it is the workspace default<br/>
        /// Example: [c56454edb818d6b14bc0d61c46025f1450b0f4012d12304ab40aacb519fcbc93]
        /// </param>
        /// <param name="optedOutMemberIds">
        /// Members that should not inherit the policy when it is the workspace default<br/>
        /// Example: [user_2abcDEFghiJKLmnoPQRstu]
        /// </param>
        /// <param name="policyType"></param>
        /// <param name="workspaceId">
        /// Workspace the policy belongs to. Required for an organization management key; a workspace-scoped key defaults to its own workspace and gets 403 for any other.<br/>
        /// Example: 0df9e665-d932-5740-b2c7-b52af166bc11
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.CapacityGuardrailPolicyResponse> CreateCapacityPolicyAsync(
            global::OpenRouter.GuardrailCapacityPolicyAuthoringConfig config,
            string name,
            global::System.Collections.Generic.IList<string>? apiKeyHashes = default,
            bool? isWorkspaceDefault = default,
            global::System.Collections.Generic.IList<string>? memberIds = default,
            bool? moveExistingAssignments = default,
            global::System.Collections.Generic.IList<string>? optedOutApiKeyHashes = default,
            global::System.Collections.Generic.IList<string>? optedOutMemberIds = default,
            global::OpenRouter.CreateCapacityGuardrailPolicyRequestPolicyType policyType = default,
            global::System.Guid? workspaceId = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}