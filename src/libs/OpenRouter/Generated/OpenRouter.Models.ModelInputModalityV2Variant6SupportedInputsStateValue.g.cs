
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant6SupportedInputsStateValue : global::System.IEquatable<ModelInputModalityV2Variant6SupportedInputsStateValue>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant6SupportedInputsStateValue(string value)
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
        public static ModelInputModalityV2Variant6SupportedInputsStateValue Array { get; } = new("array");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsStateValue Object { get; } = new("object");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsStateValue String { get; } = new("string");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsStateValue FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "array" => Array,
                "object" => Object,
                "string" => String,
                _ => new ModelInputModalityV2Variant6SupportedInputsStateValue(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "array" => true,
            "object" => true,
            "string" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ModelInputModalityV2Variant6SupportedInputsStateValue other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant6SupportedInputsStateValue other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant6SupportedInputsStateValue left, ModelInputModalityV2Variant6SupportedInputsStateValue right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant6SupportedInputsStateValue left, ModelInputModalityV2Variant6SupportedInputsStateValue right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant6SupportedInputsStateValueExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant6SupportedInputsStateValue value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant6SupportedInputsStateValue? ToEnum(string value)
        {
            return ModelInputModalityV2Variant6SupportedInputsStateValue.FromValue(value);
        }
    }
}