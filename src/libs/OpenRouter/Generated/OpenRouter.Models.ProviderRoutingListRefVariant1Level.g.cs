
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Default provider list for the workspace
    /// </summary>
    public enum ProviderRoutingListRefVariant1Level
    {
        /// <summary>
        ///
        /// </summary>
        Default,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingListRefVariant1LevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingListRefVariant1Level value)
        {
            return value switch
            {
                ProviderRoutingListRefVariant1Level.Default => "default",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingListRefVariant1Level? ToEnum(string value)
        {
            return value switch
            {
                "default" => ProviderRoutingListRefVariant1Level.Default,
                _ => null,
            };
        }
    }
}