
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GuardrailCapacityAuthoringLimit
    {
        /// <summary>
        /// Bucket capacity and per-minute refill rate.<br/>
        /// Example: 100000
        /// </summary>
        /// <example>100000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Limit { get; set; }

        /// <summary>
        /// Either `"all"` to cover every model or a non-empty list of exact model slugs.<br/>
        /// Example: all
        /// </summary>
        /// <example>all</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<global::OpenRouter.GuardrailCapacityAuthoringLimitModels?, global::System.Collections.Generic.IList<string>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.AnyOf<global::OpenRouter.GuardrailCapacityAuthoringLimitModels?, global::System.Collections.Generic.IList<string>> Models { get; set; }

        /// <summary>
        /// Rate-limit unit: per-minute tokens (`tokens`) or requests (`requests`).<br/>
        /// Example: tokens
        /// </summary>
        /// <example>tokens</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.GuardrailCapacityAuthoringLimitUnitJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.GuardrailCapacityAuthoringLimitUnit Unit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GuardrailCapacityAuthoringLimit" /> class.
        /// </summary>
        /// <param name="limit">
        /// Bucket capacity and per-minute refill rate.<br/>
        /// Example: 100000
        /// </param>
        /// <param name="models">
        /// Either `"all"` to cover every model or a non-empty list of exact model slugs.<br/>
        /// Example: all
        /// </param>
        /// <param name="unit">
        /// Rate-limit unit: per-minute tokens (`tokens`) or requests (`requests`).<br/>
        /// Example: tokens
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GuardrailCapacityAuthoringLimit(
            int limit,
            global::OpenRouter.AnyOf<global::OpenRouter.GuardrailCapacityAuthoringLimitModels?, global::System.Collections.Generic.IList<string>> models,
            global::OpenRouter.GuardrailCapacityAuthoringLimitUnit unit)
        {
            this.Limit = limit;
            this.Models = models;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GuardrailCapacityAuthoringLimit" /> class.
        /// </summary>
        public GuardrailCapacityAuthoringLimit()
        {
        }

    }
}