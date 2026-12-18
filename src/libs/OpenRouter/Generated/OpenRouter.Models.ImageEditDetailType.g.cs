
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ImageEditDetailType
    {
        /// <summary>
        ///
        /// </summary>
        ImageEditEncrypted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImageEditDetailTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImageEditDetailType value)
        {
            return value switch
            {
                ImageEditDetailType.ImageEditEncrypted => "image_edit.encrypted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImageEditDetailType? ToEnum(string value)
        {
            return value switch
            {
                "image_edit.encrypted" => ImageEditDetailType.ImageEditEncrypted,
                _ => null,
            };
        }
    }
}