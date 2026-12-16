
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
    /// Example: client
    /// </summary>
    public enum VideoReadCallItemExecution
    {
        /// <summary>
        /// your app reads the frames and audio and returns them.
        /// </summary>
        Client,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoReadCallItemExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoReadCallItemExecution value)
        {
            return value switch
            {
                VideoReadCallItemExecution.Client => "client",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoReadCallItemExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => VideoReadCallItemExecution.Client,
                _ => null,
            };
        }
    }
}