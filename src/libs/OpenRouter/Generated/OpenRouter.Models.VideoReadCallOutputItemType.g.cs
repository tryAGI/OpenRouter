
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoReadCallOutputItemType
    {
        /// <summary>
        ///
        /// </summary>
        VideoReadCallOutput,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoReadCallOutputItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoReadCallOutputItemType value)
        {
            return value switch
            {
                VideoReadCallOutputItemType.VideoReadCallOutput => "video_read_call_output",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoReadCallOutputItemType? ToEnum(string value)
        {
            return value switch
            {
                "video_read_call_output" => VideoReadCallOutputItemType.VideoReadCallOutput,
                _ => null,
            };
        }
    }
}