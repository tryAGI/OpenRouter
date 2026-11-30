
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit : global::System.IEquatable<ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit(string value)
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
        public static ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit Byte { get; } = new("byte");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit Character { get; } = new("character");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit Pixel { get; } = new("pixel");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit Second { get; } = new("second");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit Token { get; } = new("token");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "byte" => Byte,
                "character" => Character,
                "pixel" => Pixel,
                "second" => Second,
                "token" => Token,
                _ => new ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit(value),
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
        public bool Equals(ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit left, ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit left, ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit? ToEnum(string value)
        {
            return ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit.FromValue(value);
        }
    }
}