
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct VideoModelSupportedTask : global::System.IEquatable<VideoModelSupportedTask>
    {
        /// <summary>
        ///
        /// </summary>
        public VideoModelSupportedTask(string value)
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
        public static VideoModelSupportedTask Edit { get; } = new("edit");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelSupportedTask Extend { get; } = new("extend");

        /// <summary>
        ///
        /// </summary>
        public static VideoModelSupportedTask Generate { get; } = new("generate");
        /// <summary>
        ///
        /// </summary>
        public static VideoModelSupportedTask FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "edit" => Edit,
                "extend" => Extend,
                "generate" => Generate,
                _ => new VideoModelSupportedTask(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "edit" => true,
            "extend" => true,
            "generate" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(VideoModelSupportedTask other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is VideoModelSupportedTask other && Equals(other);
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
        public static bool operator ==(VideoModelSupportedTask left, VideoModelSupportedTask right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(VideoModelSupportedTask left, VideoModelSupportedTask right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoModelSupportedTaskExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoModelSupportedTask value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoModelSupportedTask? ToEnum(string value)
        {
            return VideoModelSupportedTask.FromValue(value);
        }
    }
}