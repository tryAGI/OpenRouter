
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct SpeechRequestTimestampGranularitie : global::System.IEquatable<SpeechRequestTimestampGranularitie>
    {
        /// <summary>
        ///
        /// </summary>
        public SpeechRequestTimestampGranularitie(string value)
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
        public static SpeechRequestTimestampGranularitie Character { get; } = new("character");

        /// <summary>
        ///
        /// </summary>
        public static SpeechRequestTimestampGranularitie Word { get; } = new("word");
        /// <summary>
        ///
        /// </summary>
        public static SpeechRequestTimestampGranularitie FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "character" => Character,
                "word" => Word,
                _ => new SpeechRequestTimestampGranularitie(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "character" => true,
            "word" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(SpeechRequestTimestampGranularitie other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SpeechRequestTimestampGranularitie other && Equals(other);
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
        public static bool operator ==(SpeechRequestTimestampGranularitie left, SpeechRequestTimestampGranularitie right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SpeechRequestTimestampGranularitie left, SpeechRequestTimestampGranularitie right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpeechRequestTimestampGranularitieExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpeechRequestTimestampGranularitie value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpeechRequestTimestampGranularitie? ToEnum(string value)
        {
            return SpeechRequestTimestampGranularitie.FromValue(value);
        }
    }
}