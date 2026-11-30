
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ParameterDescriptorType : global::System.IEquatable<ParameterDescriptorType>
    {
        /// <summary>
        ///
        /// </summary>
        public ParameterDescriptorType(string value)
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
        public static ParameterDescriptorType Array { get; } = new("array");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorType Boolean { get; } = new("boolean");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorType Enum { get; } = new("enum");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorType Integer { get; } = new("integer");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorType Object { get; } = new("object");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorType Range { get; } = new("range");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorType Unknown { get; } = new("unknown");
        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorType FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "array" => Array,
                "boolean" => Boolean,
                "enum" => Enum,
                "integer" => Integer,
                "object" => Object,
                "range" => Range,
                "unknown" => Unknown,
                _ => new ParameterDescriptorType(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "array" => true,
            "boolean" => true,
            "enum" => true,
            "integer" => true,
            "object" => true,
            "range" => true,
            "unknown" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ParameterDescriptorType other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ParameterDescriptorType other && Equals(other);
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
        public static bool operator ==(ParameterDescriptorType left, ParameterDescriptorType right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ParameterDescriptorType left, ParameterDescriptorType right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ParameterDescriptorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ParameterDescriptorType value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ParameterDescriptorType? ToEnum(string value)
        {
            return ParameterDescriptorType.FromValue(value);
        }
    }
}