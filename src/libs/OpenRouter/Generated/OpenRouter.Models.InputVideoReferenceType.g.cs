
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum InputVideoReferenceType
    {
        /// <summary>
        ///
        /// </summary>
        InputVideoReference,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class InputVideoReferenceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InputVideoReferenceType value)
        {
            return value switch
            {
                InputVideoReferenceType.InputVideoReference => "input_video_reference",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InputVideoReferenceType? ToEnum(string value)
        {
            return value switch
            {
                "input_video_reference" => InputVideoReferenceType.InputVideoReference,
                _ => null,
            };
        }
    }
}