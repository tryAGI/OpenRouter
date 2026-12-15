
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct DecisionsV1ExtractForecastQuestionCriteriaScale : global::System.IEquatable<DecisionsV1ExtractForecastQuestionCriteriaScale>
    {
        /// <summary>
        ///
        /// </summary>
        public DecisionsV1ExtractForecastQuestionCriteriaScale(string value)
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
        public static DecisionsV1ExtractForecastQuestionCriteriaScale Linear { get; } = new("linear");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaScale Log { get; } = new("log");
        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaScale FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "linear" => Linear,
                "log" => Log,
                _ => new DecisionsV1ExtractForecastQuestionCriteriaScale(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "linear" => true,
            "log" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(DecisionsV1ExtractForecastQuestionCriteriaScale other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is DecisionsV1ExtractForecastQuestionCriteriaScale other && Equals(other);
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
        public static bool operator ==(DecisionsV1ExtractForecastQuestionCriteriaScale left, DecisionsV1ExtractForecastQuestionCriteriaScale right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(DecisionsV1ExtractForecastQuestionCriteriaScale left, DecisionsV1ExtractForecastQuestionCriteriaScale right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractForecastQuestionCriteriaScaleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractForecastQuestionCriteriaScale value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaScale? ToEnum(string value)
        {
            return DecisionsV1ExtractForecastQuestionCriteriaScale.FromValue(value);
        }
    }
}