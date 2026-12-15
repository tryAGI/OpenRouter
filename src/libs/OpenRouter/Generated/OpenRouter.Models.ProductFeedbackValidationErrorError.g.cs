
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProductFeedbackValidationErrorError
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_values")]
        public global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<string, double?, bool?>?>? AllowedValues { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Expected { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("location")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Location { get; set; }

        /// <summary>
        /// JSON Pointer to the invalid field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackValidationErrorError" /> class.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="expected"></param>
        /// <param name="location"></param>
        /// <param name="path">
        /// JSON Pointer to the invalid field.
        /// </param>
        /// <param name="allowedValues"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProductFeedbackValidationErrorError(
            string code,
            string expected,
            string location,
            string path,
            global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<string, double?, bool?>?>? allowedValues)
        {
            this.AllowedValues = allowedValues;
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.Expected = expected ?? throw new global::System.ArgumentNullException(nameof(expected));
            this.Location = location ?? throw new global::System.ArgumentNullException(nameof(location));
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackValidationErrorError" /> class.
        /// </summary>
        public ProductFeedbackValidationErrorError()
        {
        }

    }
}