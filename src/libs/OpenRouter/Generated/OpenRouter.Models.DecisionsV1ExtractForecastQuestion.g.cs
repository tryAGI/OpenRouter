
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A forecast: one estimate per step, `criteria.horizon` steps of `criteria.interval`.
    /// </summary>
    public sealed partial class DecisionsV1ExtractForecastQuestion
    {
        /// <summary>
        /// Settings for this value type. `type` and `instructions` stay on the question, and `multi_extract_*` criteria take no `items`: the question type sets the item type.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteria Criteria { get; set; }

        /// <summary>
        /// What the answer should contain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsV1ExtractForecastQuestionTypeJsonConverter))]
        public global::OpenRouter.DecisionsV1ExtractForecastQuestionType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1ExtractForecastQuestion" /> class.
        /// </summary>
        /// <param name="criteria">
        /// Settings for this value type. `type` and `instructions` stay on the question, and `multi_extract_*` criteria take no `items`: the question type sets the item type.
        /// </param>
        /// <param name="instructions">
        /// What the answer should contain.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1ExtractForecastQuestion(
            global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteria criteria,
            string? instructions,
            global::OpenRouter.DecisionsV1ExtractForecastQuestionType type)
        {
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
            this.Instructions = instructions;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1ExtractForecastQuestion" /> class.
        /// </summary>
        public DecisionsV1ExtractForecastQuestion()
        {
        }

    }
}