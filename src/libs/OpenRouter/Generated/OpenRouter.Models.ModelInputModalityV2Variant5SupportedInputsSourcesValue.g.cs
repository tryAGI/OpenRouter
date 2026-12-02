
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant5SupportedInputsSourcesValue : global::System.IEquatable<ModelInputModalityV2Variant5SupportedInputsSourcesValue>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant5SupportedInputsSourcesValue(string value)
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
        public static ModelInputModalityV2Variant5SupportedInputsSourcesValue Base64 { get; } = new("base64");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsSourcesValue Url { get; } = new("url");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsSourcesValue FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "base64" => Base64,
                "url" => Url,
                _ => new ModelInputModalityV2Variant5SupportedInputsSourcesValue(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "base64" => true,
            "url" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ModelInputModalityV2Variant5SupportedInputsSourcesValue other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant5SupportedInputsSourcesValue other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant5SupportedInputsSourcesValue left, ModelInputModalityV2Variant5SupportedInputsSourcesValue right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant5SupportedInputsSourcesValue left, ModelInputModalityV2Variant5SupportedInputsSourcesValue right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant5SupportedInputsSourcesValueExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant5SupportedInputsSourcesValue value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsSourcesValue? ToEnum(string value)
        {
            return ModelInputModalityV2Variant5SupportedInputsSourcesValue.FromValue(value);
        }
    }
}