
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ShadowRuleByokKeyTarget
    {
        /// <summary>
        /// The model variants the credential is limited to; `null` or an empty list serves any model of its provider.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_models")]
        public global::System.Collections.Generic.IList<string>? AllowedModels { get; set; }

        /// <summary>
        /// The BYOK credential ID, for `target_byok_key_id`.<br/>
        /// Example: 3f2b9c1e-5d6a-4e7b-9c8d-0a1b2c3d4e5f
        /// </summary>
        /// <example>3f2b9c1e-5d6a-4e7b-9c8d-0a1b2c3d4e5f</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// The credential name, or its masked label when it has none.<br/>
        /// Example: Production Anthropic Key
        /// </summary>
        /// <example>Production Anthropic Key</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ShadowRuleByokKeyTarget" /> class.
        /// </summary>
        /// <param name="id">
        /// The BYOK credential ID, for `target_byok_key_id`.<br/>
        /// Example: 3f2b9c1e-5d6a-4e7b-9c8d-0a1b2c3d4e5f
        /// </param>
        /// <param name="name">
        /// The credential name, or its masked label when it has none.<br/>
        /// Example: Production Anthropic Key
        /// </param>
        /// <param name="allowedModels">
        /// The model variants the credential is limited to; `null` or an empty list serves any model of its provider.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ShadowRuleByokKeyTarget(
            global::System.Guid id,
            string name,
            global::System.Collections.Generic.IList<string>? allowedModels)
        {
            this.AllowedModels = allowedModels;
            this.Id = id;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShadowRuleByokKeyTarget" /> class.
        /// </summary>
        public ShadowRuleByokKeyTarget()
        {
        }

    }
}