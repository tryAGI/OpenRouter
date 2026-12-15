
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProductFeedbackRequestType : global::System.IEquatable<ProductFeedbackRequestType>
    {
        /// <summary>
        ///
        /// </summary>
        public ProductFeedbackRequestType(string value)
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
        public static ProductFeedbackRequestType Bug { get; } = new("bug");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestType Docs { get; } = new("docs");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestType Feature { get; } = new("feature");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestType Friction { get; } = new("friction");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestType Other { get; } = new("other");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestType Praise { get; } = new("praise");
        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestType FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "bug" => Bug,
                "docs" => Docs,
                "feature" => Feature,
                "friction" => Friction,
                "other" => Other,
                "praise" => Praise,
                _ => new ProductFeedbackRequestType(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "bug" => true,
            "docs" => true,
            "feature" => true,
            "friction" => true,
            "other" => true,
            "praise" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ProductFeedbackRequestType other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProductFeedbackRequestType other && Equals(other);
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
        public static bool operator ==(ProductFeedbackRequestType left, ProductFeedbackRequestType right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProductFeedbackRequestType left, ProductFeedbackRequestType right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProductFeedbackRequestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProductFeedbackRequestType value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProductFeedbackRequestType? ToEnum(string value)
        {
            return ProductFeedbackRequestType.FromValue(value);
        }
    }
}