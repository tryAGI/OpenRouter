
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A forecast: one estimate per step, `criteria.horizon` steps of `criteria.interval`.
    /// </summary>
    public sealed partial class DecisionsV1MultiExtractEstimateQuestion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.DecisionsV1MultiExtractEstimateQuestionCriteria Criteria { get; set; }

        /// <summary>
        /// What the answer should contain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsV1MultiExtractEstimateQuestionTypeJsonConverter))]
        public global::OpenRouter.DecisionsV1MultiExtractEstimateQuestionType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractEstimateQuestion" /> class.
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="instructions">
        /// What the answer should contain.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1MultiExtractEstimateQuestion(
            global::OpenRouter.DecisionsV1MultiExtractEstimateQuestionCriteria criteria,
            string? instructions,
            global::OpenRouter.DecisionsV1MultiExtractEstimateQuestionType type)
        {
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
            this.Instructions = instructions;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractEstimateQuestion" /> class.
        /// </summary>
        public DecisionsV1MultiExtractEstimateQuestion()
        {
        }

    }
}