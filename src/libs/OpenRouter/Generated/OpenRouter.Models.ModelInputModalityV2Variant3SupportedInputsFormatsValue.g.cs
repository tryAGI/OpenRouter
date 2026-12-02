
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant3SupportedInputsFormatsValue : global::System.IEquatable<ModelInputModalityV2Variant3SupportedInputsFormatsValue>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant3SupportedInputsFormatsValue(string value)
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
        public static ModelInputModalityV2Variant3SupportedInputsFormatsValue VideoMp4 { get; } = new("video/mp4");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant3SupportedInputsFormatsValue VideoWebm { get; } = new("video/webm");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant3SupportedInputsFormatsValue FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "video/mp4" => VideoMp4,
                "video/webm" => VideoWebm,
                _ => new ModelInputModalityV2Variant3SupportedInputsFormatsValue(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "video/mp4" => true,
            "video/webm" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ModelInputModalityV2Variant3SupportedInputsFormatsValue other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant3SupportedInputsFormatsValue other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant3SupportedInputsFormatsValue left, ModelInputModalityV2Variant3SupportedInputsFormatsValue right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant3SupportedInputsFormatsValue left, ModelInputModalityV2Variant3SupportedInputsFormatsValue right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant3SupportedInputsFormatsValueExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant3SupportedInputsFormatsValue value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant3SupportedInputsFormatsValue? ToEnum(string value)
        {
            return ModelInputModalityV2Variant3SupportedInputsFormatsValue.FromValue(value);
        }
    }
}