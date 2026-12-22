
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// The surface the feedback came from; defaults to api.<br/>
    /// Default Value: api
    /// </summary>
    public readonly partial struct ProductFeedbackRequestSource : global::System.IEquatable<ProductFeedbackRequestSource>
    {
        /// <summary>
        ///
        /// </summary>
        public ProductFeedbackRequestSource(string value)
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
        public static ProductFeedbackRequestSource Api { get; } = new("api");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestSource Ori { get; } = new("ori");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestSource Web { get; } = new("web");
        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestSource FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "api" => Api,
                "ori" => Ori,
                "web" => Web,
                _ => new ProductFeedbackRequestSource(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "api" => true,
            "ori" => true,
            "web" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ProductFeedbackRequestSource other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProductFeedbackRequestSource other && Equals(other);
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
        public static bool operator ==(ProductFeedbackRequestSource left, ProductFeedbackRequestSource right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProductFeedbackRequestSource left, ProductFeedbackRequestSource right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProductFeedbackRequestSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProductFeedbackRequestSource value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProductFeedbackRequestSource? ToEnum(string value)
        {
            return ProductFeedbackRequestSource.FromValue(value);
        }
    }
}