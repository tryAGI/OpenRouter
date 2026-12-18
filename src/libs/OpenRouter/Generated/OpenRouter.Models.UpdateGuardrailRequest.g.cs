
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"description":"Updated description","limit_usd":75,"name":"Updated Guardrail Name","reset_interval":"weekly"}
    /// </summary>
    public sealed partial class UpdateGuardrailRequest
    {
        /// <summary>
        /// Whether requests may use provisional providers, whose security practices have not been reviewed by OpenRouter. false excludes them. true and null never override an account that excludes them. Inherits the account setting when not provided.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_provisional_providers")]
        public bool? AllowProvisionalProviders { get; set; }

        /// <summary>
        /// Whether ZDR-only requests to google/* models may also use Safety Retention endpoints, which may retain prompts and responses from any request, only to prevent abuse, and do not use them for training. false allows only ZDR endpoints. A guardrail can only be more restrictive than the account setting. Inherits the account setting when not provided.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_safety_retention_google")]
        public bool? AllowSafetyRetentionGoogle { get; set; }

        /// <summary>
        /// Whether ZDR-only requests to openai/* models may also use Safety Retention endpoints, which may retain prompts and responses from any request, only to prevent abuse, and do not use them for training. false allows only ZDR endpoints. Applies only while OpenAI ZDR is on for the account or this guardrail; otherwise allow_safety_retention_other applies. Follows allow_safety_retention_other when null; on update, null clears a saved choice and omitting the field leaves it unchanged. While the account enforces ZDR for OpenAI or for other models, a guardrail can only be more restrictive than that account setting.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_safety_retention_openai")]
        public bool? AllowSafetyRetentionOpenai { get; set; }

        /// <summary>
        /// Whether ZDR-only requests to models outside the named providers (for example open-weight models on Vertex) may also use Safety Retention endpoints, which may retain prompts and responses from any request, only to prevent abuse, and do not use them for training. false allows only ZDR endpoints. A guardrail can only be more restrictive than the account setting. Inherits the account setting when not provided.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_safety_retention_other")]
        public bool? AllowSafetyRetentionOther { get; set; }

        /// <summary>
        /// Data regions through which requests governed by this guardrail must arrive. `global` is https://openrouter.ai, `europe` is https://eu.openrouter.ai, and `us` is https://us.openrouter.ai. Requests arriving through any other region are rejected. `null` leaves the ingress region unrestricted. When several guardrails apply (workspace default, member, API key), the effective regions are the intersection of every non-null value. An empty array is rejected.<br/>
        /// Example: [europe]
        /// </summary>
        /// <example>[europe]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_data_regions")]
        public global::System.Collections.Generic.IList<global::OpenRouter.GuardrailDataRegion>? AllowedDataRegions { get; set; }

        /// <summary>
        /// Array of model identifiers (slug or canonical_slug accepted)<br/>
        /// Example: [openai/gpt-5.2]
        /// </summary>
        /// <example>[openai/gpt-5.2]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_models")]
        public global::System.Collections.Generic.IList<string>? AllowedModels { get; set; }

        /// <summary>
        /// New list of allowed provider IDs<br/>
        /// Example: [openai, anthropic, deepseek]
        /// </summary>
        /// <example>[openai, anthropic, deepseek]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_providers")]
        public global::System.Collections.Generic.IList<string>? AllowedProviders { get; set; }

        /// <summary>
        /// Builtin content filters to apply. Set to null to remove. Every builtin slug supports "block", "redact", and the detect-only "flag" action.<br/>
        /// Example: [{"action":"block","slug":"regex-prompt-injection"}]
        /// </summary>
        /// <example>[{"action":"block","slug":"regex-prompt-injection"}]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("content_filter_builtins")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ContentFilterBuiltinEntryInput>? ContentFilterBuiltins { get; set; }

        /// <summary>
        /// Custom regex content filters to apply. Set to null to remove.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("content_filters")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ContentFilterEntry>? ContentFilters { get; set; }

        /// <summary>
        /// New description for the guardrail<br/>
        /// Example: Updated description
        /// </summary>
        /// <example>Updated description</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Whether this guardrail allows free endpoints that publish prompts.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_free_model_publication")]
        public bool? EnableFreeModelPublication { get; set; }

        /// <summary>
        /// Whether this guardrail allows free endpoints that train on request data.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_free_model_training")]
        public bool? EnableFreeModelTraining { get; set; }

        /// <summary>
        /// Whether this guardrail allows paid endpoints that train on request data.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_paid_model_training")]
        public bool? EnablePaidModelTraining { get; set; }

        /// <summary>
        /// Whether coding harnesses list only their vendor's own models: Codex lists OpenAI models and Claude Code and Claude Desktop list Anthropic models. Affects only the model list those harnesses request from GET /models; a model the client names directly is still routed. Any true across the workspace default, member, and API key guardrails applies.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforce_first_party_harness_models")]
        public bool? EnforceFirstPartyHarnessModels { get; set; }

        /// <summary>
        /// Route every model only to ZDR endpoints whose provider has independently verified zero data retention. Safety Retention endpoints still follow the allow_safety_retention_* choices. Null or false inherits the account setting; a guardrail can only tighten it.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforce_verified_zdr")]
        public bool? EnforceVerifiedZdr { get; set; }

        /// <summary>
        /// Deprecated. Use enforce_zdr_anthropic, enforce_zdr_openai, enforce_zdr_google, enforce_zdr_xai, and enforce_zdr_other instead. When provided, its value is copied into any of those per-provider fields that are not explicitly specified on the request.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforce_zdr")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? EnforceZdr { get; set; }

        /// <summary>
        /// Whether to enforce zero data retention for Anthropic models. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforce_zdr_anthropic")]
        public bool? EnforceZdrAnthropic { get; set; }

        /// <summary>
        /// Whether to enforce zero data retention for Google models. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforce_zdr_google")]
        public bool? EnforceZdrGoogle { get; set; }

        /// <summary>
        /// Whether to enforce zero data retention for OpenAI models. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforce_zdr_openai")]
        public bool? EnforceZdrOpenai { get; set; }

        /// <summary>
        /// Whether to enforce zero data retention for models that are not from Anthropic, OpenAI, Google, or xAI. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforce_zdr_other")]
        public bool? EnforceZdrOther { get; set; }

        /// <summary>
        /// Whether to enforce zero data retention for xAI models. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforce_zdr_xai")]
        public bool? EnforceZdrXai { get; set; }

        /// <summary>
        /// Array of model identifiers to exclude from routing (slug or canonical_slug accepted). `["all"]` blocks every model; `all` must be the only entry.<br/>
        /// Example: [openai/gpt-4o-mini]
        /// </summary>
        /// <example>[openai/gpt-4o-mini]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ignored_models")]
        public global::System.Collections.Generic.IList<string>? IgnoredModels { get; set; }

        /// <summary>
        /// List of provider IDs to exclude from routing<br/>
        /// Example: [azure]
        /// </summary>
        /// <example>[azure]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ignored_providers")]
        public global::System.Collections.Generic.IList<string>? IgnoredProviders { get; set; }

        /// <summary>
        /// Whether BYOK (bring-your-own-key) inference spend counts toward this guardrail's limit_usd, in addition to OpenRouter credit spend. Omit to leave unchanged.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_byok_in_budgets")]
        public bool? IncludeByokInBudgets { get; set; }

        /// <summary>
        /// New spending limit in USD<br/>
        /// Example: 75
        /// </summary>
        /// <example>75</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit_usd")]
        public double? LimitUsd { get; set; }

        /// <summary>
        /// New name for the guardrail<br/>
        /// Example: Updated Guardrail Name
        /// </summary>
        /// <example>Updated Guardrail Name</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Interval at which the limit resets (daily, weekly, monthly)<br/>
        /// Example: monthly
        /// </summary>
        /// <example>monthly</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reset_interval")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.GuardrailIntervalJsonConverter))]
        public global::OpenRouter.GuardrailInterval? ResetInterval { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateGuardrailRequest" /> class.
        /// </summary>
        /// <param name="allowProvisionalProviders">
        /// Whether requests may use provisional providers, whose security practices have not been reviewed by OpenRouter. false excludes them. true and null never override an account that excludes them. Inherits the account setting when not provided.<br/>
        /// Example: false
        /// </param>
        /// <param name="allowSafetyRetentionGoogle">
        /// Whether ZDR-only requests to google/* models may also use Safety Retention endpoints, which may retain prompts and responses from any request, only to prevent abuse, and do not use them for training. false allows only ZDR endpoints. A guardrail can only be more restrictive than the account setting. Inherits the account setting when not provided.<br/>
        /// Example: false
        /// </param>
        /// <param name="allowSafetyRetentionOpenai">
        /// Whether ZDR-only requests to openai/* models may also use Safety Retention endpoints, which may retain prompts and responses from any request, only to prevent abuse, and do not use them for training. false allows only ZDR endpoints. Applies only while OpenAI ZDR is on for the account or this guardrail; otherwise allow_safety_retention_other applies. Follows allow_safety_retention_other when null; on update, null clears a saved choice and omitting the field leaves it unchanged. While the account enforces ZDR for OpenAI or for other models, a guardrail can only be more restrictive than that account setting.<br/>
        /// Example: false
        /// </param>
        /// <param name="allowSafetyRetentionOther">
        /// Whether ZDR-only requests to models outside the named providers (for example open-weight models on Vertex) may also use Safety Retention endpoints, which may retain prompts and responses from any request, only to prevent abuse, and do not use them for training. false allows only ZDR endpoints. A guardrail can only be more restrictive than the account setting. Inherits the account setting when not provided.<br/>
        /// Example: false
        /// </param>
        /// <param name="allowedDataRegions">
        /// Data regions through which requests governed by this guardrail must arrive. `global` is https://openrouter.ai, `europe` is https://eu.openrouter.ai, and `us` is https://us.openrouter.ai. Requests arriving through any other region are rejected. `null` leaves the ingress region unrestricted. When several guardrails apply (workspace default, member, API key), the effective regions are the intersection of every non-null value. An empty array is rejected.<br/>
        /// Example: [europe]
        /// </param>
        /// <param name="allowedModels">
        /// Array of model identifiers (slug or canonical_slug accepted)<br/>
        /// Example: [openai/gpt-5.2]
        /// </param>
        /// <param name="allowedProviders">
        /// New list of allowed provider IDs<br/>
        /// Example: [openai, anthropic, deepseek]
        /// </param>
        /// <param name="contentFilterBuiltins">
        /// Builtin content filters to apply. Set to null to remove. Every builtin slug supports "block", "redact", and the detect-only "flag" action.<br/>
        /// Example: [{"action":"block","slug":"regex-prompt-injection"}]
        /// </param>
        /// <param name="contentFilters">
        /// Custom regex content filters to apply. Set to null to remove.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="description">
        /// New description for the guardrail<br/>
        /// Example: Updated description
        /// </param>
        /// <param name="enableFreeModelPublication">
        /// Whether this guardrail allows free endpoints that publish prompts.<br/>
        /// Example: false
        /// </param>
        /// <param name="enableFreeModelTraining">
        /// Whether this guardrail allows free endpoints that train on request data.<br/>
        /// Example: true
        /// </param>
        /// <param name="enablePaidModelTraining">
        /// Whether this guardrail allows paid endpoints that train on request data.<br/>
        /// Example: true
        /// </param>
        /// <param name="enforceFirstPartyHarnessModels">
        /// Whether coding harnesses list only their vendor's own models: Codex lists OpenAI models and Claude Code and Claude Desktop list Anthropic models. Affects only the model list those harnesses request from GET /models; a model the client names directly is still routed. Any true across the workspace default, member, and API key guardrails applies.<br/>
        /// Example: true
        /// </param>
        /// <param name="enforceVerifiedZdr">
        /// Route every model only to ZDR endpoints whose provider has independently verified zero data retention. Safety Retention endpoints still follow the allow_safety_retention_* choices. Null or false inherits the account setting; a guardrail can only tighten it.<br/>
        /// Example: false
        /// </param>
        /// <param name="enforceZdrAnthropic">
        /// Whether to enforce zero data retention for Anthropic models. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </param>
        /// <param name="enforceZdrGoogle">
        /// Whether to enforce zero data retention for Google models. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </param>
        /// <param name="enforceZdrOpenai">
        /// Whether to enforce zero data retention for OpenAI models. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </param>
        /// <param name="enforceZdrOther">
        /// Whether to enforce zero data retention for models that are not from Anthropic, OpenAI, Google, or xAI. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </param>
        /// <param name="enforceZdrXai">
        /// Whether to enforce zero data retention for xAI models. Falls back to enforce_zdr when not provided.<br/>
        /// Example: true
        /// </param>
        /// <param name="ignoredModels">
        /// Array of model identifiers to exclude from routing (slug or canonical_slug accepted). `["all"]` blocks every model; `all` must be the only entry.<br/>
        /// Example: [openai/gpt-4o-mini]
        /// </param>
        /// <param name="ignoredProviders">
        /// List of provider IDs to exclude from routing<br/>
        /// Example: [azure]
        /// </param>
        /// <param name="includeByokInBudgets">
        /// Whether BYOK (bring-your-own-key) inference spend counts toward this guardrail's limit_usd, in addition to OpenRouter credit spend. Omit to leave unchanged.<br/>
        /// Example: true
        /// </param>
        /// <param name="limitUsd">
        /// New spending limit in USD<br/>
        /// Example: 75
        /// </param>
        /// <param name="name">
        /// New name for the guardrail<br/>
        /// Example: Updated Guardrail Name
        /// </param>
        /// <param name="resetInterval">
        /// Interval at which the limit resets (daily, weekly, monthly)<br/>
        /// Example: monthly
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateGuardrailRequest(
            bool? allowProvisionalProviders,
            bool? allowSafetyRetentionGoogle,
            bool? allowSafetyRetentionOpenai,
            bool? allowSafetyRetentionOther,
            global::System.Collections.Generic.IList<global::OpenRouter.GuardrailDataRegion>? allowedDataRegions,
            global::System.Collections.Generic.IList<string>? allowedModels,
            global::System.Collections.Generic.IList<string>? allowedProviders,
            global::System.Collections.Generic.IList<global::OpenRouter.ContentFilterBuiltinEntryInput>? contentFilterBuiltins,
            global::System.Collections.Generic.IList<global::OpenRouter.ContentFilterEntry>? contentFilters,
            string? description,
            bool? enableFreeModelPublication,
            bool? enableFreeModelTraining,
            bool? enablePaidModelTraining,
            bool? enforceFirstPartyHarnessModels,
            bool? enforceVerifiedZdr,
            bool? enforceZdrAnthropic,
            bool? enforceZdrGoogle,
            bool? enforceZdrOpenai,
            bool? enforceZdrOther,
            bool? enforceZdrXai,
            global::System.Collections.Generic.IList<string>? ignoredModels,
            global::System.Collections.Generic.IList<string>? ignoredProviders,
            bool? includeByokInBudgets,
            double? limitUsd,
            string? name,
            global::OpenRouter.GuardrailInterval? resetInterval)
        {
            this.AllowProvisionalProviders = allowProvisionalProviders;
            this.AllowSafetyRetentionGoogle = allowSafetyRetentionGoogle;
            this.AllowSafetyRetentionOpenai = allowSafetyRetentionOpenai;
            this.AllowSafetyRetentionOther = allowSafetyRetentionOther;
            this.AllowedDataRegions = allowedDataRegions;
            this.AllowedModels = allowedModels;
            this.AllowedProviders = allowedProviders;
            this.ContentFilterBuiltins = contentFilterBuiltins;
            this.ContentFilters = contentFilters;
            this.Description = description;
            this.EnableFreeModelPublication = enableFreeModelPublication;
            this.EnableFreeModelTraining = enableFreeModelTraining;
            this.EnablePaidModelTraining = enablePaidModelTraining;
            this.EnforceFirstPartyHarnessModels = enforceFirstPartyHarnessModels;
            this.EnforceVerifiedZdr = enforceVerifiedZdr;
            this.EnforceZdrAnthropic = enforceZdrAnthropic;
            this.EnforceZdrGoogle = enforceZdrGoogle;
            this.EnforceZdrOpenai = enforceZdrOpenai;
            this.EnforceZdrOther = enforceZdrOther;
            this.EnforceZdrXai = enforceZdrXai;
            this.IgnoredModels = ignoredModels;
            this.IgnoredProviders = ignoredProviders;
            this.IncludeByokInBudgets = includeByokInBudgets;
            this.LimitUsd = limitUsd;
            this.Name = name;
            this.ResetInterval = resetInterval;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateGuardrailRequest" /> class.
        /// </summary>
        public UpdateGuardrailRequest()
        {
        }

    }
}