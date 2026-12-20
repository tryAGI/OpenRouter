
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PromptCacheOptionsMode : global::System.IEquatable<PromptCacheOptionsMode>
    {
        /// <summary>
        ///
        /// </summary>
        public PromptCacheOptionsMode(string value)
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
        public static PromptCacheOptionsMode Explicit { get; } = new("explicit");

        /// <summary>
        ///
        /// </summary>
        public static PromptCacheOptionsMode Implicit { get; } = new("implicit");
        /// <summary>
        ///
        /// </summary>
        public static PromptCacheOptionsMode FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "explicit" => Explicit,
                "implicit" => Implicit,
                _ => new PromptCacheOptionsMode(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "explicit" => true,
            "implicit" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(PromptCacheOptionsMode other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PromptCacheOptionsMode other && Equals(other);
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
        public static bool operator ==(PromptCacheOptionsMode left, PromptCacheOptionsMode right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PromptCacheOptionsMode left, PromptCacheOptionsMode right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PromptCacheOptionsModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptCacheOptionsMode value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptCacheOptionsMode? ToEnum(string value)
        {
            return PromptCacheOptionsMode.FromValue(value);
        }
    }
}