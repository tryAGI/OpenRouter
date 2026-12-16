
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum OutputItemVideoMetadataCallType
    {
        /// <summary>
        ///
        /// </summary>
        VideoMetadataCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OutputItemVideoMetadataCallTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OutputItemVideoMetadataCallType value)
        {
            return value switch
            {
                OutputItemVideoMetadataCallType.VideoMetadataCall => "video_metadata_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OutputItemVideoMetadataCallType? ToEnum(string value)
        {
            return value switch
            {
                "video_metadata_call" => OutputItemVideoMetadataCallType.VideoMetadataCall,
                _ => null,
            };
        }
    }
}