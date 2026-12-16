
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoReadCallItemType
    {
        /// <summary>
        ///
        /// </summary>
        VideoReadCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoReadCallItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoReadCallItemType value)
        {
            return value switch
            {
                VideoReadCallItemType.VideoReadCall => "video_read_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoReadCallItemType? ToEnum(string value)
        {
            return value switch
            {
                "video_read_call" => VideoReadCallItemType.VideoReadCall,
                _ => null,
            };
        }
    }
}