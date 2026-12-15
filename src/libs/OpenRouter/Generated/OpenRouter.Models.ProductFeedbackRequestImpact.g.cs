
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProductFeedbackRequestImpact : global::System.IEquatable<ProductFeedbackRequestImpact>
    {
        /// <summary>
        ///
        /// </summary>
        public ProductFeedbackRequestImpact(string value)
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
        public static ProductFeedbackRequestImpact Blocked { get; } = new("blocked");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestImpact Friction { get; } = new("friction");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestImpact None { get; } = new("none");

        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestImpact WorkedAround { get; } = new("worked_around");
        /// <summary>
        ///
        /// </summary>
        public static ProductFeedbackRequestImpact FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "blocked" => Blocked,
                "friction" => Friction,
                "none" => None,
                "worked_around" => WorkedAround,
                _ => new ProductFeedbackRequestImpact(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "blocked" => true,
            "friction" => true,
            "none" => true,
            "worked_around" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ProductFeedbackRequestImpact other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProductFeedbackRequestImpact other && Equals(other);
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
        public static bool operator ==(ProductFeedbackRequestImpact left, ProductFeedbackRequestImpact right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProductFeedbackRequestImpact left, ProductFeedbackRequestImpact right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProductFeedbackRequestImpactExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProductFeedbackRequestImpact value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProductFeedbackRequestImpact? ToEnum(string value)
        {
            return ProductFeedbackRequestImpact.FromValue(value);
        }
    }
}