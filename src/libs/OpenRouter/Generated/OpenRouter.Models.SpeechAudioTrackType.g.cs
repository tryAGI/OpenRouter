
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// What the track holds: `speaker` (speech), `sfx` (sound effects), `bgm` (background music), or `composite` (several categories merged because the prompt asked for it).<br/>
    /// Example: speaker
    /// </summary>
    public readonly partial struct SpeechAudioTrackType : global::System.IEquatable<SpeechAudioTrackType>
    {
        /// <summary>
        ///
        /// </summary>
        public SpeechAudioTrackType(string value)
        {
            Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        ///
        /// </summary>
        public string Value { get; }
        /// <summary>
        /// `speaker` (speech), `sfx` (sound effects), `bgm` (background music), or `composite` (several categories merged because the prompt asked for it).
        /// </summary>
        public static SpeechAudioTrackType Bgm { get; } = new("bgm");

        /// <summary>
        /// `speaker` (speech), `sfx` (sound effects), `bgm` (background music), or `composite` (several categories merged because the prompt asked for it).
        /// </summary>
        public static SpeechAudioTrackType Composite { get; } = new("composite");

        /// <summary>
        /// `speaker` (speech), `sfx` (sound effects), `bgm` (background music), or `composite` (several categories merged because the prompt asked for it).
        /// </summary>
        public static SpeechAudioTrackType Sfx { get; } = new("sfx");

        /// <summary>
        /// `speaker` (speech), `sfx` (sound effects), `bgm` (background music), or `composite` (several categories merged because the prompt asked for it).
        /// </summary>
        public static SpeechAudioTrackType Speaker { get; } = new("speaker");
        /// <summary>
        ///
        /// </summary>
        public static SpeechAudioTrackType FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "bgm" => Bgm,
                "composite" => Composite,
                "sfx" => Sfx,
                "speaker" => Speaker,
                _ => new SpeechAudioTrackType(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "bgm" => true,
            "composite" => true,
            "sfx" => true,
            "speaker" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(SpeechAudioTrackType other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SpeechAudioTrackType other && Equals(other);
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
        public static bool operator ==(SpeechAudioTrackType left, SpeechAudioTrackType right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SpeechAudioTrackType left, SpeechAudioTrackType right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpeechAudioTrackTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpeechAudioTrackType value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpeechAudioTrackType? ToEnum(string value)
        {
            return SpeechAudioTrackType.FromValue(value);
        }
    }
}