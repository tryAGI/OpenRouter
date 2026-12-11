
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The provider does not support this entry type (for example, the provider disables or requires BYOK).
    /// </summary>
    public enum ProviderRoutingProblemVariant3Code
    {
        /// <summary>
        ///
        /// </summary>
        TypeNotSupported,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingProblemVariant3CodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingProblemVariant3Code value)
        {
            return value switch
            {
                ProviderRoutingProblemVariant3Code.TypeNotSupported => "type_not_supported",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingProblemVariant3Code? ToEnum(string value)
        {
            return value switch
            {
                "type_not_supported" => ProviderRoutingProblemVariant3Code.TypeNotSupported,
                _ => null,
            };
        }
    }
}