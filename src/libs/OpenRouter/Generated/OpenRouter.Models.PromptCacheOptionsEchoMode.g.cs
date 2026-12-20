
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptCacheOptionsEchoMode
    {
        /// <summary>
        ///
        /// </summary>
        Explicit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PromptCacheOptionsEchoModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptCacheOptionsEchoMode value)
        {
            return value switch
            {
                PromptCacheOptionsEchoMode.Explicit => "explicit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptCacheOptionsEchoMode? ToEnum(string value)
        {
            return value switch
            {
                "explicit" => PromptCacheOptionsEchoMode.Explicit,
                _ => null,
            };
        }
    }
}