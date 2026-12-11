
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct UpdateProviderRoutingConfigRequestDefaultItemVariant1Type : global::System.IEquatable<UpdateProviderRoutingConfigRequestDefaultItemVariant1Type>
    {
        /// <summary>
        ///
        /// </summary>
        public UpdateProviderRoutingConfigRequestDefaultItemVariant1Type(string value)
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
        public static UpdateProviderRoutingConfigRequestDefaultItemVariant1Type Byok { get; } = new("byok");

        /// <summary>
        ///
        /// </summary>
        public static UpdateProviderRoutingConfigRequestDefaultItemVariant1Type Onprem { get; } = new("onprem");

        /// <summary>
        ///
        /// </summary>
        public static UpdateProviderRoutingConfigRequestDefaultItemVariant1Type Public { get; } = new("public");
        /// <summary>
        ///
        /// </summary>
        public static UpdateProviderRoutingConfigRequestDefaultItemVariant1Type FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "byok" => Byok,
                "onprem" => Onprem,
                "public" => Public,
                _ => new UpdateProviderRoutingConfigRequestDefaultItemVariant1Type(value),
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
        public bool Equals(UpdateProviderRoutingConfigRequestDefaultItemVariant1Type other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UpdateProviderRoutingConfigRequestDefaultItemVariant1Type other && Equals(other);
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
        public static bool operator ==(UpdateProviderRoutingConfigRequestDefaultItemVariant1Type left, UpdateProviderRoutingConfigRequestDefaultItemVariant1Type right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UpdateProviderRoutingConfigRequestDefaultItemVariant1Type left, UpdateProviderRoutingConfigRequestDefaultItemVariant1Type right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateProviderRoutingConfigRequestDefaultItemVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateProviderRoutingConfigRequestDefaultItemVariant1Type value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateProviderRoutingConfigRequestDefaultItemVariant1Type? ToEnum(string value)
        {
            return UpdateProviderRoutingConfigRequestDefaultItemVariant1Type.FromValue(value);
        }
    }
}