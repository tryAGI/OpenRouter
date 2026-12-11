
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType : global::System.IEquatable<ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType>
    {
        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType(string value)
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
        public static ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType Byok { get; } = new("byok");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType Onprem { get; } = new("onprem");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType Public { get; } = new("public");
        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "byok" => Byok,
                "onprem" => Onprem,
                "public" => Public,
                _ => new ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType(value),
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
        public bool Equals(ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType other && Equals(other);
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
        public static bool operator ==(ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType left, ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType left, ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType? ToEnum(string value)
        {
            return ProviderRoutingConfigSummaryDefaultItemVariant2SplitItemType.FromValue(value);
        }
    }
}