
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Settings for this value type. `type` and `instructions` stay on the question, and `multi_extract_*` criteria take no `items`: the question type sets the item type.
    /// </summary>
    public sealed partial class DecisionsV1MultiExtractTextQuestionCriteria
    {
        /// <summary>
        /// Probability of null above which `value` is null. Default 0.5.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("null_threshold")]
        public double? NullThreshold { get; set; }

        /// <summary>
        /// Unit label for the value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractTextQuestionCriteria" /> class.
        /// </summary>
        /// <param name="nullThreshold">
        /// Probability of null above which `value` is null. Default 0.5.
        /// </param>
        /// <param name="unit">
        /// Unit label for the value.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1MultiExtractTextQuestionCriteria(
            double? nullThreshold,
            string? unit)
        {
            this.NullThreshold = nullThreshold;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractTextQuestionCriteria" /> class.
        /// </summary>
        public DecisionsV1MultiExtractTextQuestionCriteria()
        {
        }

    }
}