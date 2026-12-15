
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A list of ISO dates. No current provider reads `criteria.null_threshold` on a list; setting it returns 400.
    /// </summary>
    public sealed partial class DecisionsV1MultiExtractDateQuestion
    {
        /// <summary>
        /// Settings for this value type. `type` and `instructions` stay on the question, and `multi_extract_*` criteria take no `items`: the question type sets the item type.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        public global::OpenRouter.DecisionsV1MultiExtractDateQuestionCriteria? Criteria { get; set; }

        /// <summary>
        /// What the answer should contain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsV1MultiExtractDateQuestionTypeJsonConverter))]
        public global::OpenRouter.DecisionsV1MultiExtractDateQuestionType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractDateQuestion" /> class.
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
        public DecisionsV1MultiExtractDateQuestion(
            global::OpenRouter.DecisionsV1MultiExtractDateQuestionCriteria? criteria,
            string? instructions,
            global::OpenRouter.DecisionsV1MultiExtractDateQuestionType type)
        {
            this.Criteria = criteria;
            this.Instructions = instructions;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1MultiExtractDateQuestion" /> class.
        /// </summary>
        public DecisionsV1MultiExtractDateQuestion()
        {
        }

    }
}