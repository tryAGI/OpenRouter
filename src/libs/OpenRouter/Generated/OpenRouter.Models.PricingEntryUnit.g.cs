
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PricingEntryUnit : global::System.IEquatable<PricingEntryUnit>
    {
        /// <summary>
        ///
        /// </summary>
        public PricingEntryUnit(string value)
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
        public static PricingEntryUnit Byte { get; } = new("byte");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Character { get; } = new("character");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Credit { get; } = new("credit");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Frame { get; } = new("frame");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Generation { get; } = new("generation");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Hour { get; } = new("hour");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Image { get; } = new("image");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Megapixel { get; } = new("megapixel");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit MegapixelSecond { get; } = new("megapixel_second");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Minute { get; } = new("minute");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Pixel { get; } = new("pixel");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Request { get; } = new("request");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit SearchUnit { get; } = new("search_unit");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Second { get; } = new("second");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit Token { get; } = new("token");
        /// <summary>
        ///
        /// </summary>
        public static PricingEntryUnit FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "byte" => Byte,
                "character" => Character,
                "credit" => Credit,
                "frame" => Frame,
                "generation" => Generation,
                "hour" => Hour,
                "image" => Image,
                "megapixel" => Megapixel,
                "megapixel_second" => MegapixelSecond,
                "minute" => Minute,
                "pixel" => Pixel,
                "request" => Request,
                "search_unit" => SearchUnit,
                "second" => Second,
                "token" => Token,
                _ => new PricingEntryUnit(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "byte" => true,
            "character" => true,
            "credit" => true,
            "frame" => true,
            "generation" => true,
            "hour" => true,
            "image" => true,
            "megapixel" => true,
            "megapixel_second" => true,
            "minute" => true,
            "pixel" => true,
            "request" => true,
            "search_unit" => true,
            "second" => true,
            "token" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(PricingEntryUnit other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PricingEntryUnit other && Equals(other);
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
        public static bool operator ==(PricingEntryUnit left, PricingEntryUnit right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PricingEntryUnit left, PricingEntryUnit right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PricingEntryUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PricingEntryUnit value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PricingEntryUnit? ToEnum(string value)
        {
            return PricingEntryUnit.FromValue(value);
        }
    }
}