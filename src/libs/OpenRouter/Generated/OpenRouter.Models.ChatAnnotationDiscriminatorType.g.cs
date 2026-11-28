
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ChatAnnotationDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        File,
        /// <summary>
        ///
        /// </summary>
        UrlCitation,
        /// <summary>
        ///
        /// </summary>
        WebSearchCitation,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatAnnotationDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatAnnotationDiscriminatorType value)
        {
            return value switch
            {
                ChatAnnotationDiscriminatorType.File => "file",
                ChatAnnotationDiscriminatorType.UrlCitation => "url_citation",
                ChatAnnotationDiscriminatorType.WebSearchCitation => "web_search_citation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatAnnotationDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "file" => ChatAnnotationDiscriminatorType.File,
                "url_citation" => ChatAnnotationDiscriminatorType.UrlCitation,
                "web_search_citation" => ChatAnnotationDiscriminatorType.WebSearchCitation,
                _ => null,
            };
        }
    }
}