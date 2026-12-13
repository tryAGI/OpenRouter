
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ReasoningDeadlineItemReason : global::System.IEquatable<ReasoningDeadlineItemReason>
    {
        /// <summary>
        ///
        /// </summary>
        public ReasoningDeadlineItemReason(string value)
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
        public static ReasoningDeadlineItemReason Activated { get; } = new("activated");

        /// <summary>
        ///
        /// </summary>
        public static ReasoningDeadlineItemReason TurnStart { get; } = new("turn_start");

        /// <summary>
        ///
        /// </summary>
        public static ReasoningDeadlineItemReason Updated { get; } = new("updated");
        /// <summary>
        ///
        /// </summary>
        public static ReasoningDeadlineItemReason FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "activated" => Activated,
                "turn_start" => TurnStart,
                "updated" => Updated,
                _ => new ReasoningDeadlineItemReason(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "activated" => true,
            "turn_start" => true,
            "updated" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ReasoningDeadlineItemReason other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ReasoningDeadlineItemReason other && Equals(other);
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
        public static bool operator ==(ReasoningDeadlineItemReason left, ReasoningDeadlineItemReason right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ReasoningDeadlineItemReason left, ReasoningDeadlineItemReason right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReasoningDeadlineItemReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReasoningDeadlineItemReason value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReasoningDeadlineItemReason? ToEnum(string value)
        {
            return ReasoningDeadlineItemReason.FromValue(value);
        }
    }
}