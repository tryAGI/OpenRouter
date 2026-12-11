
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ProviderRoutingProblemVariant5ListLevel
    {
        /// <summary>
        ///
        /// </summary>
        Default,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingProblemVariant5ListLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingProblemVariant5ListLevel value)
        {
            return value switch
            {
                ProviderRoutingProblemVariant5ListLevel.Default => "default",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingProblemVariant5ListLevel? ToEnum(string value)
        {
            return value switch
            {
                "default" => ProviderRoutingProblemVariant5ListLevel.Default,
                _ => null,
            };
        }
    }
}