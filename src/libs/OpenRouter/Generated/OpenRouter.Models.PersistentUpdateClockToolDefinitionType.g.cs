
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum PersistentUpdateClockToolDefinitionType
    {
        /// <summary>
        ///
        /// </summary>
        Clock,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PersistentUpdateClockToolDefinitionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PersistentUpdateClockToolDefinitionType value)
        {
            return value switch
            {
                PersistentUpdateClockToolDefinitionType.Clock => "clock",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PersistentUpdateClockToolDefinitionType? ToEnum(string value)
        {
            return value switch
            {
                "clock" => PersistentUpdateClockToolDefinitionType.Clock,
                _ => null,
            };
        }
    }
}