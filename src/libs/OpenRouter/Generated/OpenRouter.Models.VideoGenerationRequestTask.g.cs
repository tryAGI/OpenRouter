
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// What to do with the request. `generate` makes a new video, and treats any `video_url` input reference as a reference; omit `task` to keep each model's earlier behavior, where some models (such as Gemini Omni) treat a lone `video_url` as the source to edit; `edit` transforms the source video passed as a `video_url` input reference; `extend` continues it (or the `previous_job_id` video, on models that support continuation), and `duration` sets the length of the added segment. Only models that list the value in supported_tasks accept `edit` or `extend`.<br/>
    /// Example: edit
    /// </summary>
    public readonly partial struct VideoGenerationRequestTask : global::System.IEquatable<VideoGenerationRequestTask>
    {
        /// <summary>
        ///
        /// </summary>
        public VideoGenerationRequestTask(string value)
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
        public static VideoGenerationRequestTask Edit { get; } = new("edit");

        /// <summary>
        ///
        /// </summary>
        public static VideoGenerationRequestTask Extend { get; } = new("extend");

        /// <summary>
        ///
        /// </summary>
        public static VideoGenerationRequestTask Generate { get; } = new("generate");
        /// <summary>
        ///
        /// </summary>
        public static VideoGenerationRequestTask FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "edit" => Edit,
                "extend" => Extend,
                "generate" => Generate,
                _ => new VideoGenerationRequestTask(value),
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
        public bool Equals(VideoGenerationRequestTask other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is VideoGenerationRequestTask other && Equals(other);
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
        public static bool operator ==(VideoGenerationRequestTask left, VideoGenerationRequestTask right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(VideoGenerationRequestTask left, VideoGenerationRequestTask right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoGenerationRequestTaskExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoGenerationRequestTask value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoGenerationRequestTask? ToEnum(string value)
        {
            return VideoGenerationRequestTask.FromValue(value);
        }
    }
}