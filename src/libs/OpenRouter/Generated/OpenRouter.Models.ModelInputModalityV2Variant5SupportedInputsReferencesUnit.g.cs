
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant5SupportedInputsReferencesUnit : global::System.IEquatable<ModelInputModalityV2Variant5SupportedInputsReferencesUnit>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant5SupportedInputsReferencesUnit(string value)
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
        public static ModelInputModalityV2Variant5SupportedInputsReferencesUnit Byte { get; } = new("byte");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsReferencesUnit Character { get; } = new("character");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsReferencesUnit Pixel { get; } = new("pixel");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsReferencesUnit Second { get; } = new("second");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsReferencesUnit Token { get; } = new("token");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsReferencesUnit FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "byte" => Byte,
                "character" => Character,
                "pixel" => Pixel,
                "second" => Second,
                "token" => Token,
                _ => new ModelInputModalityV2Variant5SupportedInputsReferencesUnit(value),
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
        public bool Equals(ModelInputModalityV2Variant5SupportedInputsReferencesUnit other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant5SupportedInputsReferencesUnit other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant5SupportedInputsReferencesUnit left, ModelInputModalityV2Variant5SupportedInputsReferencesUnit right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant5SupportedInputsReferencesUnit left, ModelInputModalityV2Variant5SupportedInputsReferencesUnit right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant5SupportedInputsReferencesUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant5SupportedInputsReferencesUnit value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsReferencesUnit? ToEnum(string value)
        {
            return ModelInputModalityV2Variant5SupportedInputsReferencesUnit.FromValue(value);
        }
    }
}