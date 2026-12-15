
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Settings for this value type. `type` and `instructions` stay on the question, and `multi_extract_*` criteria take no `items`: the question type sets the item type.
    /// </summary>
    public sealed partial class DecisionsV1ExtractDurationQuestionCriteria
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
        /// seconds, minutes, hours, days, weeks, months or years.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1ExtractDurationQuestionCriteria" /> class.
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
        /// seconds, minutes, hours, days, weeks, months or years.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1ExtractDurationQuestionCriteria(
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
        /// Initializes a new instance of the <see cref="DecisionsV1ExtractDurationQuestionCriteria" /> class.
        /// </summary>
        public DecisionsV1ExtractDurationQuestionCriteria()
        {
        }

    }
}