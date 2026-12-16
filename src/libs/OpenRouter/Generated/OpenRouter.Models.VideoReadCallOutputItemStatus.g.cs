
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoReadCallOutputItemStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoReadCallOutputItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoReadCallOutputItemStatus value)
        {
            return value switch
            {
                VideoReadCallOutputItemStatus.Completed => "completed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoReadCallOutputItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => VideoReadCallOutputItemStatus.Completed,
                _ => null,
            };
        }
    }
}