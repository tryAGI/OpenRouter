
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Default Value: client
    /// </summary>
    public enum OutputItemToolSearchCallExecution
    {
        /// <summary>
        ///
        /// </summary>
        Client,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OutputItemToolSearchCallExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OutputItemToolSearchCallExecution value)
        {
            return value switch
            {
                OutputItemToolSearchCallExecution.Client => "client",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OutputItemToolSearchCallExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => OutputItemToolSearchCallExecution.Client,
                _ => null,
            };
        }
    }
}