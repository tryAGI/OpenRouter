
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Selects every option in `criteria` that applies, possibly none, in one pass. Answered only by endpoints that serve it natively; every other endpoint rejects it with `400` before anything is sent upstream.
    /// </summary>
    public sealed partial class DecisionsMultiChoiceQuestion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Criteria { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsMultiChoiceQuestionTypeJsonConverter))]
        public global::OpenRouter.DecisionsMultiChoiceQuestionType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsMultiChoiceQuestion" /> class.
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="instructions">
        /// A plain string, or a JSON object or array of structured guidance.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsMultiChoiceQuestion(
            object criteria,
            global::OpenRouter.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? instructions,
            global::OpenRouter.DecisionsMultiChoiceQuestionType type)
        {
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
            this.Instructions = instructions;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsMultiChoiceQuestion" /> class.
        /// </summary>
        public DecisionsMultiChoiceQuestion()
        {
        }

    }
}