
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum CurrentTimeReminderItemType
    {
        /// <summary>
        ///
        /// </summary>
        CurrentTimeReminder,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CurrentTimeReminderItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CurrentTimeReminderItemType value)
        {
            return value switch
            {
                CurrentTimeReminderItemType.CurrentTimeReminder => "current_time_reminder",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CurrentTimeReminderItemType? ToEnum(string value)
        {
            return value switch
            {
                "current_time_reminder" => CurrentTimeReminderItemType.CurrentTimeReminder,
                _ => null,
            };
        }
    }
}