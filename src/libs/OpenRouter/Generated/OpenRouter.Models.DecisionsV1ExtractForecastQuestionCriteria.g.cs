
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Settings for this value type. `type` and `instructions` stay on the question, and `multi_extract_*` criteria take no `items`: the question type sets the item type.
    /// </summary>
    public sealed partial class DecisionsV1ExtractForecastQuestionCriteria
    {
        /// <summary>
        /// Number of forecast steps.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("horizon")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Horizon { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interval")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsV1ExtractForecastQuestionCriteriaIntervalJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaInterval Interval { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<double?, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.AnyOf<double?, string> Max { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<double?, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.AnyOf<double?, string> Min { get; set; }

        /// <summary>
        /// Not read on this field type: no model takes a null threshold here, and a request that sets it fails with a 400.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("null_threshold")]
        public double? NullThreshold { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scale")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.DecisionsV1ExtractForecastQuestionCriteriaScaleJsonConverter))]
        public global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaScale? Scale { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("step")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<double?, global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaStepVariant2?, global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaStepVariant3?>))]
        public global::OpenRouter.AnyOf<double?, global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaStepVariant2?, global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaStepVariant3?>? Step { get; set; }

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
        /// Initializes a new instance of the <see cref="DecisionsV1ExtractForecastQuestionCriteria" /> class.
        /// </summary>
        /// <param name="horizon">
        /// Number of forecast steps.
        /// </param>
        /// <param name="interval"></param>
        /// <param name="max"></param>
        /// <param name="min"></param>
        /// <param name="nullThreshold">
        /// Not read on this field type: no model takes a null threshold here, and a request that sets it fails with a 400.
        /// </param>
        /// <param name="scale"></param>
        /// <param name="step"></param>
        /// <param name="unit">
        /// Unit label for the value.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1ExtractForecastQuestionCriteria(
            int horizon,
            global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaInterval interval,
            global::OpenRouter.AnyOf<double?, string> max,
            global::OpenRouter.AnyOf<double?, string> min,
            double? nullThreshold,
            global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaScale? scale,
            global::OpenRouter.AnyOf<double?, global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaStepVariant2?, global::OpenRouter.DecisionsV1ExtractForecastQuestionCriteriaStepVariant3?>? step,
            string? unit)
        {
            this.Horizon = horizon;
            this.Interval = interval;
            this.Max = max;
            this.Min = min;
            this.NullThreshold = nullThreshold;
            this.Scale = scale;
            this.Step = step;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1ExtractForecastQuestionCriteria" /> class.
        /// </summary>
        public DecisionsV1ExtractForecastQuestionCriteria()
        {
        }

    }
}