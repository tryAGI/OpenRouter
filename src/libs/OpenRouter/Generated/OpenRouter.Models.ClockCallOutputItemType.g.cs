
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ClockCallOutputItemType
    {
        /// <summary>
        ///
        /// </summary>
        ClockCallOutput,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ClockCallOutputItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ClockCallOutputItemType value)
        {
            return value switch
            {
                ClockCallOutputItemType.ClockCallOutput => "clock_call_output",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ClockCallOutputItemType? ToEnum(string value)
        {
            return value switch
            {
                "clock_call_output" => ClockCallOutputItemType.ClockCallOutput,
                _ => null,
            };
        }
    }
}