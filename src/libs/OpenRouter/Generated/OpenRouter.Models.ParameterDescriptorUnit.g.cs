
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ParameterDescriptorUnit : global::System.IEquatable<ParameterDescriptorUnit>
    {
        /// <summary>
        ///
        /// </summary>
        public ParameterDescriptorUnit(string value)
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
        public static ParameterDescriptorUnit Byte { get; } = new("byte");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorUnit Character { get; } = new("character");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorUnit Pixel { get; } = new("pixel");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorUnit Second { get; } = new("second");

        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorUnit Token { get; } = new("token");
        /// <summary>
        ///
        /// </summary>
        public static ParameterDescriptorUnit FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "byte" => Byte,
                "character" => Character,
                "pixel" => Pixel,
                "second" => Second,
                "token" => Token,
                _ => new ParameterDescriptorUnit(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "byte" => true,
            "character" => true,
            "pixel" => true,
            "second" => true,
            "token" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ParameterDescriptorUnit other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ParameterDescriptorUnit other && Equals(other);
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
        public static bool operator ==(ParameterDescriptorUnit left, ParameterDescriptorUnit right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ParameterDescriptorUnit left, ParameterDescriptorUnit right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ParameterDescriptorUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ParameterDescriptorUnit value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ParameterDescriptorUnit? ToEnum(string value)
        {
            return ParameterDescriptorUnit.FromValue(value);
        }
    }
}