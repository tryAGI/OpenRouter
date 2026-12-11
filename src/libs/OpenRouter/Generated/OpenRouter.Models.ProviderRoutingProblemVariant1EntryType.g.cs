
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProviderRoutingProblemVariant1EntryType : global::System.IEquatable<ProviderRoutingProblemVariant1EntryType>
    {
        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingProblemVariant1EntryType(string value)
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
        public static ProviderRoutingProblemVariant1EntryType Byok { get; } = new("byok");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingProblemVariant1EntryType Onprem { get; } = new("onprem");

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingProblemVariant1EntryType Public { get; } = new("public");
        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingProblemVariant1EntryType FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "byok" => Byok,
                "onprem" => Onprem,
                "public" => Public,
                _ => new ProviderRoutingProblemVariant1EntryType(value),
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
        public bool Equals(ProviderRoutingProblemVariant1EntryType other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProviderRoutingProblemVariant1EntryType other && Equals(other);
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
        public static bool operator ==(ProviderRoutingProblemVariant1EntryType left, ProviderRoutingProblemVariant1EntryType right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProviderRoutingProblemVariant1EntryType left, ProviderRoutingProblemVariant1EntryType right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingProblemVariant1EntryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingProblemVariant1EntryType value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingProblemVariant1EntryType? ToEnum(string value)
        {
            return ProviderRoutingProblemVariant1EntryType.FromValue(value);
        }
    }
}