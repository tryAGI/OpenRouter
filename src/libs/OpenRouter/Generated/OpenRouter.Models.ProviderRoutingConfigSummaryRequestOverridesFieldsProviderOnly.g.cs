
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly : global::System.IEquatable<ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly>
    {
        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly(string value)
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
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly Allow { get; } = new("allow");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly Ignore { get; } = new("ignore");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly Reject { get; } = new("reject");
        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "allow" => Allow,
                "ignore" => Ignore,
                "reject" => Reject,
                _ => new ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly(value),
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
        public bool Equals(ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly other && Equals(other);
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
        public static bool operator ==(ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly left, ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly left, ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnlyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly? ToEnum(string value)
        {
            return ProviderRoutingConfigSummaryRequestOverridesFieldsProviderOnly.FromValue(value);
        }
    }
}