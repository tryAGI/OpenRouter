
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct VideoModelRequiredInputModalitie : global::System.IEquatable<VideoModelRequiredInputModalitie>
    {
        /// <summary>
        ///
        /// </summary>
        public VideoModelRequiredInputModalitie(string value)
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
        public static VideoModelRequiredInputModalitie Audio { get; } = new("audio");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelRequiredInputModalitie Image { get; } = new("image");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelRequiredInputModalitie Text { get; } = new("text");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelRequiredInputModalitie Video { get; } = new("video");
        /// <summary>
        ///
        /// </summary>
        public static VideoModelRequiredInputModalitie FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "audio" => Audio,
                "image" => Image,
                "text" => Text,
                "video" => Video,
                _ => new VideoModelRequiredInputModalitie(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "audio" => true,
            "image" => true,
            "text" => true,
            "video" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(VideoModelRequiredInputModalitie other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is VideoModelRequiredInputModalitie other && Equals(other);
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
        public static bool operator ==(VideoModelRequiredInputModalitie left, VideoModelRequiredInputModalitie right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(VideoModelRequiredInputModalitie left, VideoModelRequiredInputModalitie right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoModelRequiredInputModalitieExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoModelRequiredInputModalitie value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoModelRequiredInputModalitie? ToEnum(string value)
        {
            return VideoModelRequiredInputModalitie.FromValue(value);
        }
    }
}