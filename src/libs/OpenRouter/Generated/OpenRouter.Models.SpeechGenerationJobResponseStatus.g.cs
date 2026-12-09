
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct SpeechGenerationJobResponseStatus : global::System.IEquatable<SpeechGenerationJobResponseStatus>
    {
        /// <summary>
        ///
        /// </summary>
        public SpeechGenerationJobResponseStatus(string value)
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
        public static SpeechGenerationJobResponseStatus Completed { get; } = new("completed");

        /// <summary>
        ///
        /// </summary>
        public static SpeechGenerationJobResponseStatus Failed { get; } = new("failed");

        /// <summary>
        ///
        /// </summary>
        public static SpeechGenerationJobResponseStatus InProgress { get; } = new("in_progress");

        /// <summary>
        ///
        /// </summary>
        public static SpeechGenerationJobResponseStatus Pending { get; } = new("pending");
        /// <summary>
        ///
        /// </summary>
        public static SpeechGenerationJobResponseStatus FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "completed" => Completed,
                "failed" => Failed,
                "in_progress" => InProgress,
                "pending" => Pending,
                _ => new SpeechGenerationJobResponseStatus(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "completed" => true,
            "failed" => true,
            "in_progress" => true,
            "pending" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(SpeechGenerationJobResponseStatus other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SpeechGenerationJobResponseStatus other && Equals(other);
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
        public static bool operator ==(SpeechGenerationJobResponseStatus left, SpeechGenerationJobResponseStatus right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SpeechGenerationJobResponseStatus left, SpeechGenerationJobResponseStatus right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpeechGenerationJobResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpeechGenerationJobResponseStatus value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpeechGenerationJobResponseStatus? ToEnum(string value)
        {
            return SpeechGenerationJobResponseStatus.FromValue(value);
        }
    }
}