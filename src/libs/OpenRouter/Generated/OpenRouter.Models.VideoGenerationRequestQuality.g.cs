
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// Rendering quality tier for models that support speed vs. quality modes (e.g. low = fast, high = quality). Only accepted by models that advertise supported_qualities.<br/>
    /// Example: high
    /// </summary>
    public readonly partial struct VideoGenerationRequestQuality : global::System.IEquatable<VideoGenerationRequestQuality>
    {
        /// <summary>
        ///
        /// </summary>
        public VideoGenerationRequestQuality(string value)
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
        public static VideoGenerationRequestQuality High { get; } = new("high");

        /// <summary>
        ///
        /// </summary>
        public static VideoGenerationRequestQuality Low { get; } = new("low");
        /// <summary>
        ///
        /// </summary>
        public static VideoGenerationRequestQuality FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "high" => High,
                "low" => Low,
                _ => new VideoGenerationRequestQuality(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "high" => true,
            "low" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(VideoGenerationRequestQuality other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is VideoGenerationRequestQuality other && Equals(other);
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
        public static bool operator ==(VideoGenerationRequestQuality left, VideoGenerationRequestQuality right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(VideoGenerationRequestQuality left, VideoGenerationRequestQuality right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoGenerationRequestQualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoGenerationRequestQuality value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoGenerationRequestQuality? ToEnum(string value)
        {
            return VideoGenerationRequestQuality.FromValue(value);
        }
    }
}