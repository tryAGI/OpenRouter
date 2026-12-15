
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// Set to `image` or `document` when the answer was read from an image or a PDF rather than the state text.
    /// </summary>
    public readonly partial struct DecisionsV1ExtractDateAnswerSource : global::System.IEquatable<DecisionsV1ExtractDateAnswerSource>
    {
        /// <summary>
        ///
        /// </summary>
        public DecisionsV1ExtractDateAnswerSource(string value)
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
        public static DecisionsV1ExtractDateAnswerSource Document { get; } = new("document");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractDateAnswerSource Image { get; } = new("image");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractDateAnswerSource State { get; } = new("state");
        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractDateAnswerSource FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "document" => Document,
                "image" => Image,
                "state" => State,
                _ => new DecisionsV1ExtractDateAnswerSource(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "document" => true,
            "image" => true,
            "state" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(DecisionsV1ExtractDateAnswerSource other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is DecisionsV1ExtractDateAnswerSource other && Equals(other);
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
        public static bool operator ==(DecisionsV1ExtractDateAnswerSource left, DecisionsV1ExtractDateAnswerSource right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(DecisionsV1ExtractDateAnswerSource left, DecisionsV1ExtractDateAnswerSource right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractDateAnswerSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractDateAnswerSource value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractDateAnswerSource? ToEnum(string value)
        {
            return DecisionsV1ExtractDateAnswerSource.FromValue(value);
        }
    }
}