
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProductFeedbackReceiptData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("feedback_item_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid FeedbackItemId { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>true</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("review_required")]
        public bool ReviewRequired { get; set; } = true;

        /// <summary>
        ///
        /// </summary>
        /// <default>true</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("success")]
        public bool Success { get; set; } = true;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackReceiptData" /> class.
        /// </summary>
        /// <param name="feedbackItemId"></param>
        /// <param name="reviewRequired"></param>
        /// <param name="success"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProductFeedbackReceiptData(
            global::System.Guid feedbackItemId,
            bool reviewRequired = true,
            bool success = true)
        {
            this.FeedbackItemId = feedbackItemId;
            this.ReviewRequired = reviewRequired;
            this.Success = success;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductFeedbackReceiptData" /> class.
        /// </summary>
        public ProductFeedbackReceiptData()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ProductFeedbackReceiptData"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ProductFeedbackReceiptData FromFeedbackItemId(global::System.Guid feedbackItemId)
        {
            return new ProductFeedbackReceiptData
            {
                FeedbackItemId = feedbackItemId,
            };
        }

    }
}