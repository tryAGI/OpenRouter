
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ShadowRuleEndpointTargetIneligibilityReason : global::System.IEquatable<ShadowRuleEndpointTargetIneligibilityReason>
    {
        /// <summary>
        ///
        /// </summary>
        public ShadowRuleEndpointTargetIneligibilityReason(string value)
        {
            Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        ///
        /// </summary>
        public string Value { get; }
        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ApprovalRequiredByOpenrouter { get; } = new("approval-required-by-openrouter");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ByokOnlyRequiresOwnKey { get; } = new("byok-only-requires-own-key");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason DataRegionNotAllowedByGuardrail { get; } = new("data-region-not-allowed-by-guardrail");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason FreeModelPublicationViolationByAccount { get; } = new("free-model-publication-violation-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason FreeModelPublicationViolationByGuardrail { get; } = new("free-model-publication-violation-by-guardrail");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason FreeModelTrainingViolationByAccount { get; } = new("free-model-training-violation-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason FreeModelTrainingViolationByGuardrail { get; } = new("free-model-training-violation-by-guardrail");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ModelAuthorBlockedByAccount { get; } = new("model-author-blocked-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ModelAuthorNotAllowedByAccount { get; } = new("model-author-not-allowed-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ModelIgnoredByGuardrail { get; } = new("model-ignored-by-guardrail");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ModelNotServedByRequiredPreset { get; } = new("model-not-served-by-required-preset");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason PaidModelTrainingViolationByAccount { get; } = new("paid-model-training-violation-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason PaidModelTrainingViolationByGuardrail { get; } = new("paid-model-training-violation-by-guardrail");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason PrivateEndpointRequiresOwnKey { get; } = new("private-endpoint-requires-own-key");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ProviderIgnoredByAccount { get; } = new("provider-ignored-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ProviderIgnoredByGuardrail { get; } = new("provider-ignored-by-guardrail");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ProviderNotAllowedByAccount { get; } = new("provider-not-allowed-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ProviderNotAllowedByGuardrail { get; } = new("provider-not-allowed-by-guardrail");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ProviderRequiresWorkspaceKey { get; } = new("provider-requires-workspace-key");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ProvisionalProviderNotAllowedByAccount { get; } = new("provisional-provider-not-allowed-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ProvisionalProviderNotAllowedByGuardrail { get; } = new("provisional-provider-not-allowed-by-guardrail");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ServiceTierDisabledByWorkspace { get; } = new("service-tier-disabled-by-workspace");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason VerifiedZdrViolationByAccount { get; } = new("verified-zdr-violation-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason VerifiedZdrViolationByGuardrail { get; } = new("verified-zdr-violation-by-guardrail");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ZdrViolationByAccount { get; } = new("zdr-violation-by-account");

        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason ZdrViolationByGuardrail { get; } = new("zdr-violation-by-guardrail");
        /// <summary>
        ///
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "approval-required-by-openrouter" => ApprovalRequiredByOpenrouter,
                "byok-only-requires-own-key" => ByokOnlyRequiresOwnKey,
                "data-region-not-allowed-by-guardrail" => DataRegionNotAllowedByGuardrail,
                "free-model-publication-violation-by-account" => FreeModelPublicationViolationByAccount,
                "free-model-publication-violation-by-guardrail" => FreeModelPublicationViolationByGuardrail,
                "free-model-training-violation-by-account" => FreeModelTrainingViolationByAccount,
                "free-model-training-violation-by-guardrail" => FreeModelTrainingViolationByGuardrail,
                "model-author-blocked-by-account" => ModelAuthorBlockedByAccount,
                "model-author-not-allowed-by-account" => ModelAuthorNotAllowedByAccount,
                "model-ignored-by-guardrail" => ModelIgnoredByGuardrail,
                "model-not-served-by-required-preset" => ModelNotServedByRequiredPreset,
                "paid-model-training-violation-by-account" => PaidModelTrainingViolationByAccount,
                "paid-model-training-violation-by-guardrail" => PaidModelTrainingViolationByGuardrail,
                "private-endpoint-requires-own-key" => PrivateEndpointRequiresOwnKey,
                "provider-ignored-by-account" => ProviderIgnoredByAccount,
                "provider-ignored-by-guardrail" => ProviderIgnoredByGuardrail,
                "provider-not-allowed-by-account" => ProviderNotAllowedByAccount,
                "provider-not-allowed-by-guardrail" => ProviderNotAllowedByGuardrail,
                "provider-requires-workspace-key" => ProviderRequiresWorkspaceKey,
                "provisional-provider-not-allowed-by-account" => ProvisionalProviderNotAllowedByAccount,
                "provisional-provider-not-allowed-by-guardrail" => ProvisionalProviderNotAllowedByGuardrail,
                "service-tier-disabled-by-workspace" => ServiceTierDisabledByWorkspace,
                "verified-zdr-violation-by-account" => VerifiedZdrViolationByAccount,
                "verified-zdr-violation-by-guardrail" => VerifiedZdrViolationByGuardrail,
                "zdr-violation-by-account" => ZdrViolationByAccount,
                "zdr-violation-by-guardrail" => ZdrViolationByGuardrail,
                _ => new ShadowRuleEndpointTargetIneligibilityReason(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "approval-required-by-openrouter" => true,
            "byok-only-requires-own-key" => true,
            "data-region-not-allowed-by-guardrail" => true,
            "free-model-publication-violation-by-account" => true,
            "free-model-publication-violation-by-guardrail" => true,
            "free-model-training-violation-by-account" => true,
            "free-model-training-violation-by-guardrail" => true,
            "model-author-blocked-by-account" => true,
            "model-author-not-allowed-by-account" => true,
            "model-ignored-by-guardrail" => true,
            "model-not-served-by-required-preset" => true,
            "paid-model-training-violation-by-account" => true,
            "paid-model-training-violation-by-guardrail" => true,
            "private-endpoint-requires-own-key" => true,
            "provider-ignored-by-account" => true,
            "provider-ignored-by-guardrail" => true,
            "provider-not-allowed-by-account" => true,
            "provider-not-allowed-by-guardrail" => true,
            "provider-requires-workspace-key" => true,
            "provisional-provider-not-allowed-by-account" => true,
            "provisional-provider-not-allowed-by-guardrail" => true,
            "service-tier-disabled-by-workspace" => true,
            "verified-zdr-violation-by-account" => true,
            "verified-zdr-violation-by-guardrail" => true,
            "zdr-violation-by-account" => true,
            "zdr-violation-by-guardrail" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ShadowRuleEndpointTargetIneligibilityReason other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ShadowRuleEndpointTargetIneligibilityReason other && Equals(other);
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            return global::System.StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ShadowRuleEndpointTargetIneligibilityReason left, ShadowRuleEndpointTargetIneligibilityReason right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ShadowRuleEndpointTargetIneligibilityReason left, ShadowRuleEndpointTargetIneligibilityReason right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ShadowRuleEndpointTargetIneligibilityReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ShadowRuleEndpointTargetIneligibilityReason value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ShadowRuleEndpointTargetIneligibilityReason? ToEnum(string value)
        {
            return ShadowRuleEndpointTargetIneligibilityReason.FromValue(value);
        }
    }
}