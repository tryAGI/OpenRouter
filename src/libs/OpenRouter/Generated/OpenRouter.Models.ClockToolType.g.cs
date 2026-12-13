
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ClockToolType
    {
        /// <summary>
        ///
        /// </summary>
        Clock,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ClockToolTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ClockToolType value)
        {
            return value switch
            {
                ClockToolType.Clock => "clock",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ClockToolType? ToEnum(string value)
        {
            return value switch
            {
                "clock" => ClockToolType.Clock,
                _ => null,
            };
        }
    }
}