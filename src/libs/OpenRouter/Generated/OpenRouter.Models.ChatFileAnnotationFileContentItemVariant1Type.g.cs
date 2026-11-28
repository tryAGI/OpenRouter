
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ChatFileAnnotationFileContentItemVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatFileAnnotationFileContentItemVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatFileAnnotationFileContentItemVariant1Type value)
        {
            return value switch
            {
                ChatFileAnnotationFileContentItemVariant1Type.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatFileAnnotationFileContentItemVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "text" => ChatFileAnnotationFileContentItemVariant1Type.Text,
                _ => null,
            };
        }
    }
}