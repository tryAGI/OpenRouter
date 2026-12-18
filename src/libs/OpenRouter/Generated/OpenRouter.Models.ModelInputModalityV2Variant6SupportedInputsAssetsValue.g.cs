
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant6SupportedInputsAssetsValue : global::System.IEquatable<ModelInputModalityV2Variant6SupportedInputsAssetsValue>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant6SupportedInputsAssetsValue(string value)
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
        public static ModelInputModalityV2Variant6SupportedInputsAssetsValue Jpeg { get; } = new("jpeg");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsAssetsValue Jpg { get; } = new("jpg");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsAssetsValue Pdf { get; } = new("pdf");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsAssetsValue Png { get; } = new("png");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsAssetsValue Webp { get; } = new("webp");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsAssetsValue FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "jpeg" => Jpeg,
                "jpg" => Jpg,
                "pdf" => Pdf,
                "png" => Png,
                "webp" => Webp,
                _ => new ModelInputModalityV2Variant6SupportedInputsAssetsValue(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "jpeg" => true,
            "jpg" => true,
            "pdf" => true,
            "png" => true,
            "webp" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ModelInputModalityV2Variant6SupportedInputsAssetsValue other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant6SupportedInputsAssetsValue other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant6SupportedInputsAssetsValue left, ModelInputModalityV2Variant6SupportedInputsAssetsValue right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant6SupportedInputsAssetsValue left, ModelInputModalityV2Variant6SupportedInputsAssetsValue right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant6SupportedInputsAssetsValueExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant6SupportedInputsAssetsValue value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsAssetsValue? ToEnum(string value)
        {
            return ModelInputModalityV2Variant6SupportedInputsAssetsValue.FromValue(value);
        }
    }
}