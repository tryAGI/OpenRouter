
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionsV1MultiExtractDateQuestionCriteria
    {
        /// <summary>
        /// Probability of null above which `value` is null. Default 0.5.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("null_threshold")]
        public double? NullThreshold { get; set; }

        /// <summary>
        /// ISO date that anchors dates written without a year. Every question in a request that sets it must set the same date.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference_date")]
        public string? ReferenceDate { get; set; }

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
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractDateQuestionCriteria" /> class.
        /// </summary>
        /// <param name="nullThreshold">
        /// Probability of null above which `value` is null. Default 0.5.
        /// </param>
        /// <param name="referenceDate">
        /// ISO date that anchors dates written without a year. Every question in a request that sets it must set the same date.
        /// </param>
        /// <param name="unit">
        /// Unit label for the value.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1MultiExtractDateQuestionCriteria(
            double? nullThreshold,
            string? referenceDate,
            string? unit)
        {
            this.NullThreshold = nullThreshold;
            this.ReferenceDate = referenceDate;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractDateQuestionCriteria" /> class.
        /// </summary>
        public DecisionsV1MultiExtractDateQuestionCriteria()
        {
        }

    }
}