
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProviderRoutingConfigSummaryDefaultItemVariant1Type : global::System.IEquatable<ProviderRoutingConfigSummaryDefaultItemVariant1Type>
    {
        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingConfigSummaryDefaultItemVariant1Type(string value)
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
        public static ProviderRoutingConfigSummaryDefaultItemVariant1Type Byok { get; } = new("byok");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryDefaultItemVariant1Type Onprem { get; } = new("onprem");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryDefaultItemVariant1Type Public { get; } = new("public");
        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryDefaultItemVariant1Type FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "byok" => Byok,
                "onprem" => Onprem,
                "public" => Public,
                _ => new ProviderRoutingConfigSummaryDefaultItemVariant1Type(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "byok" => true,
            "onprem" => true,
            "public" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ProviderRoutingConfigSummaryDefaultItemVariant1Type other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProviderRoutingConfigSummaryDefaultItemVariant1Type other && Equals(other);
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
        public static bool operator ==(ProviderRoutingConfigSummaryDefaultItemVariant1Type left, ProviderRoutingConfigSummaryDefaultItemVariant1Type right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProviderRoutingConfigSummaryDefaultItemVariant1Type left, ProviderRoutingConfigSummaryDefaultItemVariant1Type right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingConfigSummaryDefaultItemVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingConfigSummaryDefaultItemVariant1Type value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingConfigSummaryDefaultItemVariant1Type? ToEnum(string value)
        {
            return ProviderRoutingConfigSummaryDefaultItemVariant1Type.FromValue(value);
        }
    }
}