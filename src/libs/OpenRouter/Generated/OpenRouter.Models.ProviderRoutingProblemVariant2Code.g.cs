
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The provider has no live endpoint for this entry type.
    /// </summary>
    public enum ProviderRoutingProblemVariant2Code
    {
        /// <summary>
        ///
        /// </summary>
        EndpointNotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingProblemVariant2CodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingProblemVariant2Code value)
        {
            return value switch
            {
                ProviderRoutingProblemVariant2Code.EndpointNotFound => "endpoint_not_found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingProblemVariant2Code? ToEnum(string value)
        {
            return value switch
            {
                "endpoint_not_found" => ProviderRoutingProblemVariant2Code.EndpointNotFound,
                _ => null,
            };
        }
    }
}