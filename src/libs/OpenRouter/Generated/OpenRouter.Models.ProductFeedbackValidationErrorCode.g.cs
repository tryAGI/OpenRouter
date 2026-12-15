
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public enum ProductFeedbackValidationErrorCode
    {
        /// <summary>
        ///
        /// </summary>
        ValidationFailed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProductFeedbackValidationErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProductFeedbackValidationErrorCode value)
        {
            return value switch
            {
                ProductFeedbackValidationErrorCode.ValidationFailed => "validation_failed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProductFeedbackValidationErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "validation_failed" => ProductFeedbackValidationErrorCode.ValidationFailed,
                _ => null,
            };
        }
    }
}