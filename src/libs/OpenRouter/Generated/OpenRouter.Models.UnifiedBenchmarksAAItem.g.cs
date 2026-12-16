
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// One model's Artificial Analysis index scores. Each score is the model's best on that index across the configurations Artificial Analysis evaluated (for example reasoning levels), so two indexes of one model can come from different configurations. The deprecated Coding Index and Agentic Index fields are null for every model: Artificial Analysis has retired those indexes.<br/>
    /// Example: {"agentic_index":null,"coding_agent_index":64.2,"coding_agent_name":"Claude Code","coding_index":null,"cyber_index":36.4,"decision_index":75.7,"display_name":"GPT-4o","economics_index":57.2,"engineering_index":60.4,"finance_and_accounting_index":58.1,"healthcare_and_medical_index":56.9,"intelligence_index":71.4,"legal_index":52.3,"model_permaslug":"openai/gpt-4o","multilingual_index":82,"openness_index":33.3,"pricing":{"completion":"0.00001","prompt":"0.0000025"},"source":"artificial-analysis","strategy_and_ops_index":61.7}
    /// </summary>
    public sealed partial class UnifiedBenchmarksAAItem
    {
        /// <summary>
        /// Deprecated: Artificial Analysis has retired its Agentic Index and no longer publishes it. Always null.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentic_index")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public double? AgenticIndex { get; set; }

        /// <summary>
        /// Artificial Analysis Coding Agent Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Each configuration pairs the model with a coding agent and reasoning effort; the score is the best across them. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 64.2F
        /// </summary>
        /// <example>64.2F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("coding_agent_index")]
        public double? CodingAgentIndex { get; set; }

        /// <summary>
        /// Coding agent the `coding_agent_index` score was measured in, as Artificial Analysis names it. Null when `coding_agent_index` is null or its configuration names no agent.<br/>
        /// Example: Claude Code
        /// </summary>
        /// <example>Claude Code</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("coding_agent_name")]
        public string? CodingAgentName { get; set; }

        /// <summary>
        /// Deprecated: Artificial Analysis has retired its Coding Index and no longer publishes it. Always null.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("coding_index")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public double? CodingIndex { get; set; }

        /// <summary>
        /// Artificial Analysis Cyber Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 36.4F
        /// </summary>
        /// <example>36.4F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cyber_index")]
        public double? CyberIndex { get; set; }

        /// <summary>
        /// Artificial Analysis Decision Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Published for decision models and for the language models Artificial Analysis evaluates on decision tasks. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 75.7F
        /// </summary>
        /// <example>75.7F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision_index")]
        public double? DecisionIndex { get; set; }

        /// <summary>
        /// Model name as listed on Artificial Analysis.<br/>
        /// Example: GPT-4o
        /// </summary>
        /// <example>GPT-4o</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// Artificial Analysis Economics Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 57.2F
        /// </summary>
        /// <example>57.2F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("economics_index")]
        public double? EconomicsIndex { get; set; }

        /// <summary>
        /// Artificial Analysis Engineering Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 60.4F
        /// </summary>
        /// <example>60.4F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("engineering_index")]
        public double? EngineeringIndex { get; set; }

        /// <summary>
        /// Artificial Analysis Finance &amp; Accounting Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 58.1F
        /// </summary>
        /// <example>58.1F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("finance_and_accounting_index")]
        public double? FinanceAndAccountingIndex { get; set; }

        /// <summary>
        /// Artificial Analysis Healthcare &amp; Medical Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 56.9F
        /// </summary>
        /// <example>56.9F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("healthcare_and_medical_index")]
        public double? HealthcareAndMedicalIndex { get; set; }

        /// <summary>
        /// Artificial Analysis Intelligence Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 71.4F
        /// </summary>
        /// <example>71.4F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("intelligence_index")]
        public double? IntelligenceIndex { get; set; }

        /// <summary>
        /// Artificial Analysis Legal Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 52.3F
        /// </summary>
        /// <example>52.3F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("legal_index")]
        public double? LegalIndex { get; set; }

        /// <summary>
        /// Stable OpenRouter model identifier.<br/>
        /// Example: openai/gpt-4o
        /// </summary>
        /// <example>openai/gpt-4o</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_permaslug")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModelPermaslug { get; set; }

        /// <summary>
        /// Artificial Analysis Multilingual Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 82
        /// </summary>
        /// <example>82</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("multilingual_index")]
        public double? MultilingualIndex { get; set; }

        /// <summary>
        /// Artificial Analysis Openness Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 33.3F
        /// </summary>
        /// <example>33.3F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("openness_index")]
        public double? OpennessIndex { get; set; }

        /// <summary>
        /// OpenRouter pricing per token for this model. Null if pricing is unavailable.<br/>
        /// Example: {"completion":"0.000015","prompt":"0.000003"}
        /// </summary>
        /// <example>{"completion":"0.000015","prompt":"0.000003"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pricing")]
        public global::OpenRouter.UnifiedBenchmarkPricing? Pricing { get; set; }

        /// <summary>
        /// Benchmark source discriminator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UnifiedBenchmarksAAItemSourceJsonConverter))]
        public global::OpenRouter.UnifiedBenchmarksAAItemSource Source { get; set; }

        /// <summary>
        /// Artificial Analysis Strategy &amp; Ops Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 61.7F
        /// </summary>
        /// <example>61.7F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("strategy_and_ops_index")]
        public double? StrategyAndOpsIndex { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UnifiedBenchmarksAAItem" /> class.
        /// </summary>
        /// <param name="displayName">
        /// Model name as listed on Artificial Analysis.<br/>
        /// Example: GPT-4o
        /// </param>
        /// <param name="modelPermaslug">
        /// Stable OpenRouter model identifier.<br/>
        /// Example: openai/gpt-4o
        /// </param>
        /// <param name="codingAgentIndex">
        /// Artificial Analysis Coding Agent Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Each configuration pairs the model with a coding agent and reasoning effort; the score is the best across them. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 64.2F
        /// </param>
        /// <param name="codingAgentName">
        /// Coding agent the `coding_agent_index` score was measured in, as Artificial Analysis names it. Null when `coding_agent_index` is null or its configuration names no agent.<br/>
        /// Example: Claude Code
        /// </param>
        /// <param name="cyberIndex">
        /// Artificial Analysis Cyber Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 36.4F
        /// </param>
        /// <param name="decisionIndex">
        /// Artificial Analysis Decision Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Published for decision models and for the language models Artificial Analysis evaluates on decision tasks. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 75.7F
        /// </param>
        /// <param name="economicsIndex">
        /// Artificial Analysis Economics Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 57.2F
        /// </param>
        /// <param name="engineeringIndex">
        /// Artificial Analysis Engineering Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 60.4F
        /// </param>
        /// <param name="financeAndAccountingIndex">
        /// Artificial Analysis Finance &amp; Accounting Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 58.1F
        /// </param>
        /// <param name="healthcareAndMedicalIndex">
        /// Artificial Analysis Healthcare &amp; Medical Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 56.9F
        /// </param>
        /// <param name="intelligenceIndex">
        /// Artificial Analysis Intelligence Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 71.4F
        /// </param>
        /// <param name="legalIndex">
        /// Artificial Analysis Legal Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 52.3F
        /// </param>
        /// <param name="multilingualIndex">
        /// Artificial Analysis Multilingual Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 82
        /// </param>
        /// <param name="opennessIndex">
        /// Artificial Analysis Openness Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 33.3F
        /// </param>
        /// <param name="pricing">
        /// OpenRouter pricing per token for this model. Null if pricing is unavailable.<br/>
        /// Example: {"completion":"0.000015","prompt":"0.000003"}
        /// </param>
        /// <param name="source">
        /// Benchmark source discriminator.
        /// </param>
        /// <param name="strategyAndOpsIndex">
        /// Artificial Analysis Strategy &amp; Ops Index score, on a 0-100 scale: the model's best across the configurations Artificial Analysis evaluated. Higher is better. One of the six Artificial Analysis Capability Indexes. Null when Artificial Analysis has not published a score for the model.<br/>
        /// Example: 61.7F
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UnifiedBenchmarksAAItem(
            string displayName,
            string modelPermaslug,
            double? codingAgentIndex,
            string? codingAgentName,
            double? cyberIndex,
            double? decisionIndex,
            double? economicsIndex,
            double? engineeringIndex,
            double? financeAndAccountingIndex,
            double? healthcareAndMedicalIndex,
            double? intelligenceIndex,
            double? legalIndex,
            double? multilingualIndex,
            double? opennessIndex,
            global::OpenRouter.UnifiedBenchmarkPricing? pricing,
            global::OpenRouter.UnifiedBenchmarksAAItemSource source,
            double? strategyAndOpsIndex)
        {
            this.CodingAgentIndex = codingAgentIndex;
            this.CodingAgentName = codingAgentName;
            this.CyberIndex = cyberIndex;
            this.DecisionIndex = decisionIndex;
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.EconomicsIndex = economicsIndex;
            this.EngineeringIndex = engineeringIndex;
            this.FinanceAndAccountingIndex = financeAndAccountingIndex;
            this.HealthcareAndMedicalIndex = healthcareAndMedicalIndex;
            this.IntelligenceIndex = intelligenceIndex;
            this.LegalIndex = legalIndex;
            this.ModelPermaslug = modelPermaslug ?? throw new global::System.ArgumentNullException(nameof(modelPermaslug));
            this.MultilingualIndex = multilingualIndex;
            this.OpennessIndex = opennessIndex;
            this.Pricing = pricing;
            this.Source = source;
            this.StrategyAndOpsIndex = strategyAndOpsIndex;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UnifiedBenchmarksAAItem" /> class.
        /// </summary>
        public UnifiedBenchmarksAAItem()
        {
        }

    }
}