
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Another name for a `noul` question. It is answered exactly as `noul` and its answer has type `noul`.
    /// </summary>
    public sealed partial class DecisionsV1PredicateQuestion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        public global::OpenRouter.DecisionsV1PredicateQuestionCriteria? Criteria { get; set; }

        /// <summary>
        /// A plain string, or a JSON object or array of structured guidance.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>))]
        public global::OpenRouter.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsV1PredicateQuestionTypeJsonConverter))]
        public global::OpenRouter.DecisionsV1PredicateQuestionType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1PredicateQuestion" /> class.
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="instructions">
        /// A plain string, or a JSON object or array of structured guidance.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1PredicateQuestion(
            global::OpenRouter.DecisionsV1PredicateQuestionCriteria? criteria,
            global::OpenRouter.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? instructions,
            global::OpenRouter.DecisionsV1PredicateQuestionType type)
        {
            this.Criteria = criteria;
            this.Instructions = instructions;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1PredicateQuestion" /> class.
        /// </summary>
        public DecisionsV1PredicateQuestion()
        {
        }

    }
}