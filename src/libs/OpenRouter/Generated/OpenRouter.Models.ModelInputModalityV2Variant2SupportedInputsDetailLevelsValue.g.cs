
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue : global::System.IEquatable<ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue(string value)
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
        public static ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue Auto { get; } = new("auto");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue High { get; } = new("high");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue Low { get; } = new("low");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue Original { get; } = new("original");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "auto" => Auto,
                "high" => High,
                "low" => Low,
                "original" => Original,
                _ => new ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "auto" => true,
            "high" => true,
            "low" => true,
            "original" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue left, ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue left, ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant2SupportedInputsDetailLevelsValueExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue? ToEnum(string value)
        {
            return ModelInputModalityV2Variant2SupportedInputsDetailLevelsValue.FromValue(value);
        }
    }
}