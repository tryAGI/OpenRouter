
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A length of time.
    /// </summary>
    public sealed partial class DecisionsV1ExtractDurationQuestion
    {
        /// <summary>
        /// Settings for this value type. `type` and `instructions` stay on the question, and `multi_extract_*` criteria take no `items`: the question type sets the item type.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        public global::OpenRouter.DecisionsV1ExtractDurationQuestionCriteria? Criteria { get; set; }

        /// <summary>
        /// What the answer should contain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsV1ExtractDurationQuestionTypeJsonConverter))]
        public global::OpenRouter.DecisionsV1ExtractDurationQuestionType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1ExtractDurationQuestion" /> class.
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
        public DecisionsV1ExtractDurationQuestion(
            global::OpenRouter.DecisionsV1ExtractDurationQuestionCriteria? criteria,
            string? instructions,
            global::OpenRouter.DecisionsV1ExtractDurationQuestionType type)
        {
            this.Criteria = criteria;
            this.Instructions = instructions;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1ExtractDurationQuestion" /> class.
        /// </summary>
        public DecisionsV1ExtractDurationQuestion()
        {
        }

    }
}