
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ChatWebSearchCitationAnnotationType
    {
        /// <summary>
        ///
        /// </summary>
        WebSearchCitation,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatWebSearchCitationAnnotationTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatWebSearchCitationAnnotationType value)
        {
            return value switch
            {
                ChatWebSearchCitationAnnotationType.WebSearchCitation => "web_search_citation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatWebSearchCitationAnnotationType? ToEnum(string value)
        {
            return value switch
            {
                "web_search_citation" => ChatWebSearchCitationAnnotationType.WebSearchCitation,
                _ => null,
            };
        }
    }
}