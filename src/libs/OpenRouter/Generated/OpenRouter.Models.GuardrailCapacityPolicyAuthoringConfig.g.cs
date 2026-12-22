
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"bucket_by":["member","model"],"limits":[{"limit":100000,"models":"all","unit":"tokens"}]}
    /// </summary>
    public sealed partial class GuardrailCapacityPolicyAuthoringConfig
    {
        /// <summary>
        /// Distinct dimensions defining each rate-limit bucket. Must include `member` or `api_key` and end with `model`.<br/>
        /// Example: [member, model]
        /// </summary>
        /// <example>[member, model]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("bucket_by")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.GuardrailCapacityPolicyAuthoringConfigBucketByItem> BucketBy { get; set; }

        /// <summary>
        /// One or more per-minute token or request limits (up to 200 entries and 200 listed models total).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limits")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.GuardrailCapacityAuthoringLimit> Limits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GuardrailCapacityPolicyAuthoringConfig" /> class.
        /// </summary>
        /// <param name="bucketBy">
        /// Distinct dimensions defining each rate-limit bucket. Must include `member` or `api_key` and end with `model`.<br/>
        /// Example: [member, model]
        /// </param>
        /// <param name="limits">
        /// One or more per-minute token or request limits (up to 200 entries and 200 listed models total).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GuardrailCapacityPolicyAuthoringConfig(
            global::System.Collections.Generic.IList<global::OpenRouter.GuardrailCapacityPolicyAuthoringConfigBucketByItem> bucketBy,
            global::System.Collections.Generic.IList<global::OpenRouter.GuardrailCapacityAuthoringLimit> limits)
        {
            this.BucketBy = bucketBy ?? throw new global::System.ArgumentNullException(nameof(bucketBy));
            this.Limits = limits ?? throw new global::System.ArgumentNullException(nameof(limits));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GuardrailCapacityPolicyAuthoringConfig" /> class.
        /// </summary>
        public GuardrailCapacityPolicyAuthoringConfig()
        {
        }

    }
}