
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// Resolution the model renders and bills at when the request omits resolution. Omitted when the model does not publish one.
    /// </summary>
    public readonly partial struct VideoModelDefaultResolution : global::System.IEquatable<VideoModelDefaultResolution>
    {
        /// <summary>
        ///
        /// </summary>
        public VideoModelDefaultResolution(string value)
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
        public static VideoModelDefaultResolution x1080p { get; } = new("1080p");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelDefaultResolution x1k { get; } = new("1K");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelDefaultResolution x2k { get; } = new("2K");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelDefaultResolution x360p { get; } = new("360p");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelDefaultResolution x480p { get; } = new("480p");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelDefaultResolution x4k { get; } = new("4K");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelDefaultResolution x720p { get; } = new("720p");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelDefaultResolution x768p { get; } = new("768p");
        /// <summary>
        ///
        /// </summary>
        public static VideoModelDefaultResolution FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "1080p" => x1080p,
                "1K" => x1k,
                "2K" => x2k,
                "360p" => x360p,
                "480p" => x480p,
                "4K" => x4k,
                "720p" => x720p,
                "768p" => x768p,
                _ => new VideoModelDefaultResolution(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "1080p" => true,
            "1K" => true,
            "2K" => true,
            "360p" => true,
            "480p" => true,
            "4K" => true,
            "720p" => true,
            "768p" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(VideoModelDefaultResolution other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is VideoModelDefaultResolution other && Equals(other);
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
        public static bool operator ==(VideoModelDefaultResolution left, VideoModelDefaultResolution right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(VideoModelDefaultResolution left, VideoModelDefaultResolution right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoModelDefaultResolutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoModelDefaultResolution value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoModelDefaultResolution? ToEnum(string value)
        {
            return VideoModelDefaultResolution.FromValue(value);
        }
    }
}