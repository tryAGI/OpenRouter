
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Per-model provider list
    /// </summary>
    public enum ProviderRoutingListRefVariant2Level
    {
        /// <summary>
        ///
        /// </summary>
        Model,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingListRefVariant2LevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingListRefVariant2Level value)
        {
            return value switch
            {
                ProviderRoutingListRefVariant2Level.Model => "model",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingListRefVariant2Level? ToEnum(string value)
        {
            return value switch
            {
                "model" => ProviderRoutingListRefVariant2Level.Model,
                _ => null,
            };
        }
    }
}