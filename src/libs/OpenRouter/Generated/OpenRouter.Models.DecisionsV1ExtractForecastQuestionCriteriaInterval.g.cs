
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct DecisionsV1ExtractForecastQuestionCriteriaInterval : global::System.IEquatable<DecisionsV1ExtractForecastQuestionCriteriaInterval>
    {
        /// <summary>
        ///
        /// </summary>
        public DecisionsV1ExtractForecastQuestionCriteriaInterval(string value)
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
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval Day { get; } = new("day");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval Hour { get; } = new("hour");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval Minute { get; } = new("minute");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval Month { get; } = new("month");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval Quarter { get; } = new("quarter");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval Step { get; } = new("step");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval Week { get; } = new("week");

        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval Year { get; } = new("year");
        /// <summary>
        ///
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "day" => Day,
                "hour" => Hour,
                "minute" => Minute,
                "month" => Month,
                "quarter" => Quarter,
                "step" => Step,
                "week" => Week,
                "year" => Year,
                _ => new DecisionsV1ExtractForecastQuestionCriteriaInterval(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "day" => true,
            "hour" => true,
            "minute" => true,
            "month" => true,
            "quarter" => true,
            "step" => true,
            "week" => true,
            "year" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(DecisionsV1ExtractForecastQuestionCriteriaInterval other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is DecisionsV1ExtractForecastQuestionCriteriaInterval other && Equals(other);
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
        public static bool operator ==(DecisionsV1ExtractForecastQuestionCriteriaInterval left, DecisionsV1ExtractForecastQuestionCriteriaInterval right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(DecisionsV1ExtractForecastQuestionCriteriaInterval left, DecisionsV1ExtractForecastQuestionCriteriaInterval right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionsV1ExtractForecastQuestionCriteriaIntervalExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionsV1ExtractForecastQuestionCriteriaInterval value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionsV1ExtractForecastQuestionCriteriaInterval? ToEnum(string value)
        {
            return DecisionsV1ExtractForecastQuestionCriteriaInterval.FromValue(value);
        }
    }
}