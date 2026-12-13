
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum PersistentConfigurationUpdateItemType
    {
        /// <summary>
        ///
        /// </summary>
        ConfigurationUpdate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PersistentConfigurationUpdateItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PersistentConfigurationUpdateItemType value)
        {
            return value switch
            {
                PersistentConfigurationUpdateItemType.ConfigurationUpdate => "configuration_update",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PersistentConfigurationUpdateItemType? ToEnum(string value)
        {
            return value switch
            {
                "configuration_update" => PersistentConfigurationUpdateItemType.ConfigurationUpdate,
                _ => null,
            };
        }
    }
}