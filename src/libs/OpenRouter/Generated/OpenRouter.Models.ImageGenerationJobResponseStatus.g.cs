
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ImageGenerationJobResponseStatus : global::System.IEquatable<ImageGenerationJobResponseStatus>
    {
        /// <summary>
        ///
        /// </summary>
        public ImageGenerationJobResponseStatus(string value)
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
        public static ImageGenerationJobResponseStatus Completed { get; } = new("completed");

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationJobResponseStatus Failed { get; } = new("failed");

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationJobResponseStatus InProgress { get; } = new("in_progress");

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationJobResponseStatus Pending { get; } = new("pending");
        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationJobResponseStatus FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "completed" => Completed,
                "failed" => Failed,
                "in_progress" => InProgress,
                "pending" => Pending,
                _ => new ImageGenerationJobResponseStatus(value),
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
        public bool Equals(ImageGenerationJobResponseStatus other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ImageGenerationJobResponseStatus other && Equals(other);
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
        public static bool operator ==(ImageGenerationJobResponseStatus left, ImageGenerationJobResponseStatus right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ImageGenerationJobResponseStatus left, ImageGenerationJobResponseStatus right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImageGenerationJobResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImageGenerationJobResponseStatus value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImageGenerationJobResponseStatus? ToEnum(string value)
        {
            return ImageGenerationJobResponseStatus.FromValue(value);
        }
    }
}