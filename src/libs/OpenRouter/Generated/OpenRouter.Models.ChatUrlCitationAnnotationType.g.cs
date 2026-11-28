
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ChatUrlCitationAnnotationType
    {
        /// <summary>
        ///
        /// </summary>
        UrlCitation,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatUrlCitationAnnotationTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatUrlCitationAnnotationType value)
        {
            return value switch
            {
                ChatUrlCitationAnnotationType.UrlCitation => "url_citation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatUrlCitationAnnotationType? ToEnum(string value)
        {
            return value switch
            {
                "url_citation" => ChatUrlCitationAnnotationType.UrlCitation,
                _ => null,
            };
        }
    }
}