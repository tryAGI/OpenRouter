
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ClockCallItemType
    {
        /// <summary>
        ///
        /// </summary>
        ClockCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ClockCallItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ClockCallItemType value)
        {
            return value switch
            {
                ClockCallItemType.ClockCall => "clock_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ClockCallItemType? ToEnum(string value)
        {
            return value switch
            {
                "clock_call" => ClockCallItemType.ClockCall,
                _ => null,
            };
        }
    }
}