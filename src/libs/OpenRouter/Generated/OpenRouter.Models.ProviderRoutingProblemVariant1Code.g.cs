
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// No live provider matches this slug, or the private provider lacks a grant.
    /// </summary>
    public enum ProviderRoutingProblemVariant1Code
    {
        /// <summary>
        ///
        /// </summary>
        ProviderNotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingProblemVariant1CodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingProblemVariant1Code value)
        {
            return value switch
            {
                ProviderRoutingProblemVariant1Code.ProviderNotFound => "provider_not_found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingProblemVariant1Code? ToEnum(string value)
        {
            return value switch
            {
                "provider_not_found" => ProviderRoutingProblemVariant1Code.ProviderNotFound,
                _ => null,
            };
        }
    }
}