
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoMetadataCallOutputItemType
    {
        /// <summary>
        ///
        /// </summary>
        VideoMetadataCallOutput,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoMetadataCallOutputItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoMetadataCallOutputItemType value)
        {
            return value switch
            {
                VideoMetadataCallOutputItemType.VideoMetadataCallOutput => "video_metadata_call_output",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoMetadataCallOutputItemType? ToEnum(string value)
        {
            return value switch
            {
                "video_metadata_call_output" => VideoMetadataCallOutputItemType.VideoMetadataCallOutput,
                _ => null,
            };
        }
    }
}