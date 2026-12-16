
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum OutputItemVideoReadCallType
    {
        /// <summary>
        ///
        /// </summary>
        VideoReadCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OutputItemVideoReadCallTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OutputItemVideoReadCallType value)
        {
            return value switch
            {
                OutputItemVideoReadCallType.VideoReadCall => "video_read_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OutputItemVideoReadCallType? ToEnum(string value)
        {
            return value switch
            {
                "video_read_call" => OutputItemVideoReadCallType.VideoReadCall,
                _ => null,
            };
        }
    }
}