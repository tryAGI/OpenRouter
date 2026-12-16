
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Where the video is read. Only `client` is supported: your app reads the frames and audio and returns them.<br/>
    /// Example: client
    /// </summary>
    public enum VideoReadCallOutputItemExecution
    {
        /// <summary>
        /// your app reads the frames and audio and returns them.
        /// </summary>
        Client,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoReadCallOutputItemExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoReadCallOutputItemExecution value)
        {
            return value switch
            {
                VideoReadCallOutputItemExecution.Client => "client",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoReadCallOutputItemExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => VideoReadCallOutputItemExecution.Client,
                _ => null,
            };
        }
    }
}