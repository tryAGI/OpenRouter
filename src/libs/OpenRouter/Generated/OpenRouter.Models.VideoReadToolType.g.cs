
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoReadToolType
    {
        /// <summary>
        ///
        /// </summary>
        VideoRead,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoReadToolTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoReadToolType value)
        {
            return value switch
            {
                VideoReadToolType.VideoRead => "video_read",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoReadToolType? ToEnum(string value)
        {
            return value switch
            {
                "video_read" => VideoReadToolType.VideoRead,
                _ => null,
            };
        }
    }
}