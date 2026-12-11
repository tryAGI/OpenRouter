
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// No live model accessible to this account matches this permaslug.
    /// </summary>
    public enum ProviderRoutingProblemVariant4Code
    {
        /// <summary>
        ///
        /// </summary>
        ModelNotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderRoutingProblemVariant4CodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderRoutingProblemVariant4Code value)
        {
            return value switch
            {
                ProviderRoutingProblemVariant4Code.ModelNotFound => "model_not_found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderRoutingProblemVariant4Code? ToEnum(string value)
        {
            return value switch
            {
                "model_not_found" => ProviderRoutingProblemVariant4Code.ModelNotFound,
                _ => null,
            };
        }
    }
}