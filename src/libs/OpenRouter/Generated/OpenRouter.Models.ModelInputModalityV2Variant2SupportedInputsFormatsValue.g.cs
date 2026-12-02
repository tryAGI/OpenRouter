
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant2SupportedInputsFormatsValue : global::System.IEquatable<ModelInputModalityV2Variant2SupportedInputsFormatsValue>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant2SupportedInputsFormatsValue(string value)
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
        public static ModelInputModalityV2Variant2SupportedInputsFormatsValue ImageGif { get; } = new("image/gif");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsFormatsValue ImageJpeg { get; } = new("image/jpeg");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsFormatsValue ImagePng { get; } = new("image/png");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsFormatsValue ImageWebp { get; } = new("image/webp");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsFormatsValue FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "image/gif" => ImageGif,
                "image/jpeg" => ImageJpeg,
                "image/png" => ImagePng,
                "image/webp" => ImageWebp,
                _ => new ModelInputModalityV2Variant2SupportedInputsFormatsValue(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "image/gif" => true,
            "image/jpeg" => true,
            "image/png" => true,
            "image/webp" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ModelInputModalityV2Variant2SupportedInputsFormatsValue other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant2SupportedInputsFormatsValue other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant2SupportedInputsFormatsValue left, ModelInputModalityV2Variant2SupportedInputsFormatsValue right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant2SupportedInputsFormatsValue left, ModelInputModalityV2Variant2SupportedInputsFormatsValue right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant2SupportedInputsFormatsValueExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant2SupportedInputsFormatsValue value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsFormatsValue? ToEnum(string value)
        {
            return ModelInputModalityV2Variant2SupportedInputsFormatsValue.FromValue(value);
        }
    }
}