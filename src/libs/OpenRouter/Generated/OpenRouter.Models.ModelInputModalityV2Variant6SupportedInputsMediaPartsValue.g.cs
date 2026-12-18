
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant6SupportedInputsMediaPartsValue : global::System.IEquatable<ModelInputModalityV2Variant6SupportedInputsMediaPartsValue>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant6SupportedInputsMediaPartsValue(string value)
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
        public static ModelInputModalityV2Variant6SupportedInputsMediaPartsValue File { get; } = new("file");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsMediaPartsValue ImageUrl { get; } = new("image_url");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsMediaPartsValue InputAudio { get; } = new("input_audio");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsMediaPartsValue VideoUrl { get; } = new("video_url");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsMediaPartsValue FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "file" => File,
                "image_url" => ImageUrl,
                "input_audio" => InputAudio,
                "video_url" => VideoUrl,
                _ => new ModelInputModalityV2Variant6SupportedInputsMediaPartsValue(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "file" => true,
            "image_url" => true,
            "input_audio" => true,
            "video_url" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ModelInputModalityV2Variant6SupportedInputsMediaPartsValue other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant6SupportedInputsMediaPartsValue other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant6SupportedInputsMediaPartsValue left, ModelInputModalityV2Variant6SupportedInputsMediaPartsValue right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant6SupportedInputsMediaPartsValue left, ModelInputModalityV2Variant6SupportedInputsMediaPartsValue right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant6SupportedInputsMediaPartsValueExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant6SupportedInputsMediaPartsValue value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsMediaPartsValue? ToEnum(string value)
        {
            return ModelInputModalityV2Variant6SupportedInputsMediaPartsValue.FromValue(value);
        }
    }
}