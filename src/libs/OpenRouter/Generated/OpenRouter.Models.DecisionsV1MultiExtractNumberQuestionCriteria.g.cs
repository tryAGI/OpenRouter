
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Settings for this value type. `type` and `instructions` stay on the question, and `multi_extract_*` criteria take no `items`: the question type sets the item type.
    /// </summary>
    public sealed partial class DecisionsV1MultiExtractNumberQuestionCriteria
    {
        /// <summary>
        /// Decimal places kept in `value`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decimals")]
        public int? Decimals { get; set; }

        /// <summary>
        /// Whole numbers only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("integer")]
        public bool? Integer { get; set; }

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
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractNumberQuestionCriteria" /> class.
        /// </summary>
        /// <param name="decimals">
        /// Decimal places kept in `value`.
        /// </param>
        /// <param name="integer">
        /// Whole numbers only.
        /// </param>
        /// <param name="nullThreshold">
        /// Probability of null above which `value` is null. Default 0.5.
        /// </param>
        /// <param name="unit">
        /// Unit label for the value.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1MultiExtractNumberQuestionCriteria(
            int? decimals,
            bool? integer,
            double? nullThreshold,
            string? unit)
        {
            this.Decimals = decimals;
            this.Integer = integer;
            this.NullThreshold = nullThreshold;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractNumberQuestionCriteria" /> class.
        /// </summary>
        public DecisionsV1MultiExtractNumberQuestionCriteria()
        {
        }

    }
}