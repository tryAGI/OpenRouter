
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks : global::System.IEquatable<ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks>
    {
        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks(string value)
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
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks Allow { get; } = new("allow");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks Ignore { get; } = new("ignore");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks Reject { get; } = new("reject");
        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "allow" => Allow,
                "ignore" => Ignore,
                "reject" => Reject,
                _ => new ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "allow" => true,
            "ignore" => true,
            "reject" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks other && Equals(other);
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
        public static bool operator ==(ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks left, ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks left, ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacksExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks? ToEnum(string value)
        {
            return ProviderRoutingConfigSummaryRequestOverridesFieldsProviderAllowFallbacks.FromValue(value);
        }
    }
}