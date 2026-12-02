
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Merges per policy type: a policy ID attaches that policy, `null` removes the type, and an omitted type is unchanged; an unknown type is rejected. Every type is validated before any is written.<br/>
    /// Example: {"budget":"6f1c2d3e-4b5a-4c7d-8e9f-0a1b2c3d4e5f","moderation":null}
    /// </summary>
    public sealed partial class UpdateScimGroupPolicyAssignmentRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budget")]
        public global::System.Guid? Budget { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_availability")]
        public global::System.Guid? ModelAvailability { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("moderation")]
        public global::System.Guid? Moderation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate_limit")]
        public global::System.Guid? RateLimit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateScimGroupPolicyAssignmentRequest" /> class.
        /// </summary>
        /// <param name="budget"></param>
        /// <param name="modelAvailability"></param>
        /// <param name="moderation"></param>
        /// <param name="rateLimit"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateScimGroupPolicyAssignmentRequest(
            global::System.Guid? budget,
            global::System.Guid? modelAvailability,
            global::System.Guid? moderation,
            global::System.Guid? rateLimit)
        {
            this.Budget = budget;
            this.ModelAvailability = modelAvailability;
            this.Moderation = moderation;
            this.RateLimit = rateLimit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateScimGroupPolicyAssignmentRequest" /> class.
        /// </summary>
        public UpdateScimGroupPolicyAssignmentRequest()
        {
        }

    }
}