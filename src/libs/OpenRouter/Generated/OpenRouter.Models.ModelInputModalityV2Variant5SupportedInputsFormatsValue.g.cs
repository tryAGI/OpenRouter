
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ModelInputModalityV2Variant5SupportedInputsFormatsValue : global::System.IEquatable<ModelInputModalityV2Variant5SupportedInputsFormatsValue>
    {
        /// <summary>
        ///
        /// </summary>
        public ModelInputModalityV2Variant5SupportedInputsFormatsValue(string value)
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
        public static ModelInputModalityV2Variant5SupportedInputsFormatsValue ApplicationJson { get; } = new("application/json");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsFormatsValue ApplicationPdf { get; } = new("application/pdf");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsFormatsValue TextCsv { get; } = new("text/csv");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsFormatsValue TextHtml { get; } = new("text/html");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsFormatsValue TextMarkdown { get; } = new("text/markdown");

        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsFormatsValue TextPlain { get; } = new("text/plain");
        /// <summary>
        ///
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsFormatsValue FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "application/json" => ApplicationJson,
                "application/pdf" => ApplicationPdf,
                "text/csv" => TextCsv,
                "text/html" => TextHtml,
                "text/markdown" => TextMarkdown,
                "text/plain" => TextPlain,
                _ => new ModelInputModalityV2Variant5SupportedInputsFormatsValue(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "application/json" => true,
            "application/pdf" => true,
            "text/csv" => true,
            "text/html" => true,
            "text/markdown" => true,
            "text/plain" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ModelInputModalityV2Variant5SupportedInputsFormatsValue other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ModelInputModalityV2Variant5SupportedInputsFormatsValue other && Equals(other);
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
        public static bool operator ==(ModelInputModalityV2Variant5SupportedInputsFormatsValue left, ModelInputModalityV2Variant5SupportedInputsFormatsValue right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ModelInputModalityV2Variant5SupportedInputsFormatsValue left, ModelInputModalityV2Variant5SupportedInputsFormatsValue right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelInputModalityV2Variant5SupportedInputsFormatsValueExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelInputModalityV2Variant5SupportedInputsFormatsValue value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelInputModalityV2Variant5SupportedInputsFormatsValue? ToEnum(string value)
        {
            return ModelInputModalityV2Variant5SupportedInputsFormatsValue.FromValue(value);
        }
    }
}