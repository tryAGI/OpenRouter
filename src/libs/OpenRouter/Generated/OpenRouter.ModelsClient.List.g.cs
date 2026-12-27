
#nullable enable

namespace OpenRouter
{
    public partial class ModelsClient
    {


        private static readonly global::OpenRouter.EndPointSecurityRequirement s_ListSecurityRequirement0 =
            new global::OpenRouter.EndPointSecurityRequirement
            {
                Authorizations = new global::OpenRouter.EndPointAuthorizationRequirement[]
                {                    new global::OpenRouter.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "Bearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::OpenRouter.EndPointSecurityRequirement[] s_ListSecurityRequirements =
            new global::OpenRouter.EndPointSecurityRequirement[]
            {                s_ListSecurityRequirement0,
            };
        partial void PrepareListArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref int? offset,
            ref int? limit,
            ref global::OpenRouter.GetModelsCategory? category,
            ref string? supportedParameters,
            ref string? outputModalities,
            ref global::OpenRouter.GetModelsSort? sort,
            ref string? q,
            ref string? inputModalities,
            ref string? endpoints,
            ref int? context,
            ref double? minPrice,
            ref double? maxPrice,
            ref string? arch,
            ref string? modelAuthors,
            ref string? providers,
            ref global::OpenRouter.GetModelsDistillable? distillable,
            ref global::OpenRouter.GetModelsZdr? zdr,
            ref global::OpenRouter.GetModelsRegion? region,
            ref double? minOutputPrice,
            ref double? maxOutputPrice,
            ref int? minAgeDays,
            ref int? maxAgeDays,
            ref double? minIntelligenceIndex,
            ref double? maxIntelligenceIndex,
            ref double? minCodingIndex,
            ref double? maxCodingIndex,
            ref double? minAgenticIndex,
            ref double? maxAgenticIndex,
            ref double? minFinanceAndAccountingIndex,
            ref double? maxFinanceAndAccountingIndex,
            ref double? minStrategyAndOpsIndex,
            ref double? maxStrategyAndOpsIndex,
            ref double? minLegalIndex,
            ref double? maxLegalIndex,
            ref double? minHealthcareAndMedicalIndex,
            ref double? maxHealthcareAndMedicalIndex,
            ref double? minEngineeringIndex,
            ref double? maxEngineeringIndex,
            ref double? minEconomicsIndex,
            ref double? maxEconomicsIndex,
            ref double? minCyberIndex,
            ref double? maxCyberIndex,
            ref double? minOpennessIndex,
            ref double? maxOpennessIndex,
            ref double? minMultilingualIndex,
            ref double? maxMultilingualIndex,
            ref double? minDecisionIndex,
            ref double? maxDecisionIndex,
            ref double? minCodingAgentIndex,
            ref double? maxCodingAgentIndex,
            ref double? minToolSuccessRate,
            ref double? maxToolSuccessRate);
        partial void PrepareListRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            int? offset,
            int? limit,
            global::OpenRouter.GetModelsCategory? category,
            string? supportedParameters,
            string? outputModalities,
            global::OpenRouter.GetModelsSort? sort,
            string? q,
            string? inputModalities,
            string? endpoints,
            int? context,
            double? minPrice,
            double? maxPrice,
            string? arch,
            string? modelAuthors,
            string? providers,
            global::OpenRouter.GetModelsDistillable? distillable,
            global::OpenRouter.GetModelsZdr? zdr,
            global::OpenRouter.GetModelsRegion? region,
            double? minOutputPrice,
            double? maxOutputPrice,
            int? minAgeDays,
            int? maxAgeDays,
            double? minIntelligenceIndex,
            double? maxIntelligenceIndex,
            double? minCodingIndex,
            double? maxCodingIndex,
            double? minAgenticIndex,
            double? maxAgenticIndex,
            double? minFinanceAndAccountingIndex,
            double? maxFinanceAndAccountingIndex,
            double? minStrategyAndOpsIndex,
            double? maxStrategyAndOpsIndex,
            double? minLegalIndex,
            double? maxLegalIndex,
            double? minHealthcareAndMedicalIndex,
            double? maxHealthcareAndMedicalIndex,
            double? minEngineeringIndex,
            double? maxEngineeringIndex,
            double? minEconomicsIndex,
            double? maxEconomicsIndex,
            double? minCyberIndex,
            double? maxCyberIndex,
            double? minOpennessIndex,
            double? maxOpennessIndex,
            double? minMultilingualIndex,
            double? maxMultilingualIndex,
            double? minDecisionIndex,
            double? maxDecisionIndex,
            double? minCodingAgentIndex,
            double? maxCodingAgentIndex,
            double? minToolSuccessRate,
            double? maxToolSuccessRate);
        partial void ProcessListResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessListResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// List all models and their properties<br/>
        /// Lists the models available to the caller with their pricing, context length, modalities, and supported parameters, plus presets when the caller is authenticated. An unfiltered call returns every text-output model (often several hundred KB of JSON or more; set `output_modalities` to list models with other outputs); use `limit` and `offset` to cap the result and filters such as `q`, `output_modalities`, `input_modalities`, or `supported_parameters` to narrow it (`sort` only reorders), or call `GET /api/v1/model/{author}/{slug}` to inspect a single catalog model. `category` is a usage shortlist, not a catalog filter: it returns only the top 20 models in that category by past-week token usage, never presets, and cannot be combined with `limit`, `offset`, or `supported_parameters`.
        /// </summary>
        /// <param name="offset">
        /// Number of records to skip for pagination. When both offset and limit are omitted, the full list is returned<br/>
        /// Default Value: 0<br/>
        /// Example: 0
        /// </param>
        /// <param name="limit">
        /// Maximum number of records to return (max 1000). When both offset and limit are omitted, the full list is returned<br/>
        /// Default Value: 500<br/>
        /// Example: 500
        /// </param>
        /// <param name="category">
        /// Filter models by use case category<br/>
        /// Example: programming
        /// </param>
        /// <param name="supportedParameters">
        /// Filter models by supported parameter (comma-separated)<br/>
        /// Example: temperature
        /// </param>
        /// <param name="outputModalities">
        /// Filter models by output modality. Accepts a comma-separated list of modalities (text, image, embeddings, audio, video, rerank, decisions, speech, transcription) or "all" to include all models. Defaults to "text".<br/>
        /// Example: text
        /// </param>
        /// <param name="sort">
        /// Sort the returned models server-side. Prefer this over fetching the full list and sorting client-side. Options: pricing-low-to-high, pricing-high-to-low (average prompt/completion price), context-high-to-low (context length), throughput-high-to-low, latency-low-to-high (recent median performance), most-popular, top-weekly (tokens processed in the last week), newest (creation date), &lt;index&gt;-high-to-low for each Artificial Analysis index (the coding and agentic sorts are deprecated: Artificial Analysis has retired those indexes, so they order by canonical slug and variant alone), design-arena-elo-high-to-low (best Design Arena ELO across arenas). Models without a score for the chosen benchmark are placed last. The decision sort ranks decision models, so pass output_modalities=decisions or all with it. When omitted, the existing default ordering is preserved.<br/>
        /// Example: newest
        /// </param>
        /// <param name="q">
        /// Free-text search by model name or slug.<br/>
        /// Example: gpt-4
        /// </param>
        /// <param name="inputModalities">
        /// Filter models by input modality. Comma-separated list of: text, image, audio, file.<br/>
        /// Example: text,image
        /// </param>
        /// <param name="endpoints">
        /// Filter models by the request API paths they serve, as listed in each model's `endpoints` field. Comma-separated; a model must serve every listed path. Valid values: /api/v1/chat/completions, /api/v1/completions, /api/v1/messages, /api/v1/responses, /api/v1/embeddings, /api/v1/rerank, /api/v1/decisions, /api/alpha/extractions, /api/v1/videos, /api/v1/audio/speech, /api/v1/audio/transcriptions, /api/v1/images, /api/v1/batches. Alias paths (/api/alpha/decisions, /api/v1/images/generations) are also accepted and match their documented path. When set without `output_modalities`, models of every output modality are considered (the companion `/api/alpha/extractions` route is served by text and decisions models alike).<br/>
        /// Example: /api/alpha/extractions
        /// </param>
        /// <param name="context">
        /// Minimum context length (tokens). Models with smaller context are excluded.<br/>
        /// Example: 128000
        /// </param>
        /// <param name="minPrice">
        /// Minimum prompt price in $/M tokens.<br/>
        /// Example: 0
        /// </param>
        /// <param name="maxPrice">
        /// Maximum prompt price in $/M tokens.<br/>
        /// Example: 10
        /// </param>
        /// <param name="arch">
        /// Filter models by architecture/model family (e.g. GPT, Claude, Gemini, Llama).<br/>
        /// Example: GPT
        /// </param>
        /// <param name="modelAuthors">
        /// Filter models by the organization that created the model. Comma-separated list of author slugs.<br/>
        /// Example: openai,anthropic
        /// </param>
        /// <param name="providers">
        /// Filter models by hosting provider. Comma-separated list of provider names.<br/>
        /// Example: OpenAI,Anthropic
        /// </param>
        /// <param name="distillable">
        /// Filter by distillation capability. "true" returns only distillable models, "false" excludes them.<br/>
        /// Example: true
        /// </param>
        /// <param name="zdr">
        /// Filter to models with zero data retention endpoints. "true" includes Safety Retention endpoints, which may keep safety-flagged prompts for abuse monitoring; "strict" excludes them. Combined with `region`, a single endpoint must be both ZDR and in that region.<br/>
        /// Example: true
        /// </param>
        /// <param name="region">
        /// Filter to models with endpoints in the given data region ("eu" or "us").<br/>
        /// Example: eu
        /// </param>
        /// <param name="minOutputPrice">
        /// Minimum completion (output) price in $/M tokens.<br/>
        /// Example: 0
        /// </param>
        /// <param name="maxOutputPrice">
        /// Maximum completion (output) price in $/M tokens.<br/>
        /// Example: 10
        /// </param>
        /// <param name="minAgeDays">
        /// Minimum model age in days since its creation date.<br/>
        /// Example: 0
        /// </param>
        /// <param name="maxAgeDays">
        /// Maximum model age in days since its creation date.<br/>
        /// Example: 90
        /// </param>
        /// <param name="minIntelligenceIndex">
        /// Minimum Artificial Analysis Intelligence Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxIntelligenceIndex">
        /// Maximum Artificial Analysis Intelligence Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minCodingIndex">
        /// Deprecated: Artificial Analysis has retired its Coding Index; no model has a score, so this matches no model.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxCodingIndex">
        /// Deprecated: Artificial Analysis has retired its Coding Index; no model has a score, so this matches no model.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minAgenticIndex">
        /// Deprecated: Artificial Analysis has retired its Agentic Index; no model has a score, so this matches no model.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxAgenticIndex">
        /// Deprecated: Artificial Analysis has retired its Agentic Index; no model has a score, so this matches no model.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minFinanceAndAccountingIndex">
        /// Minimum Artificial Analysis Finance &amp; Accounting Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxFinanceAndAccountingIndex">
        /// Maximum Artificial Analysis Finance &amp; Accounting Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minStrategyAndOpsIndex">
        /// Minimum Artificial Analysis Strategy &amp; Ops Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxStrategyAndOpsIndex">
        /// Maximum Artificial Analysis Strategy &amp; Ops Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minLegalIndex">
        /// Minimum Artificial Analysis Legal Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxLegalIndex">
        /// Maximum Artificial Analysis Legal Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minHealthcareAndMedicalIndex">
        /// Minimum Artificial Analysis Healthcare &amp; Medical Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxHealthcareAndMedicalIndex">
        /// Maximum Artificial Analysis Healthcare &amp; Medical Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minEngineeringIndex">
        /// Minimum Artificial Analysis Engineering Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxEngineeringIndex">
        /// Maximum Artificial Analysis Engineering Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minEconomicsIndex">
        /// Minimum Artificial Analysis Economics Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxEconomicsIndex">
        /// Maximum Artificial Analysis Economics Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minCyberIndex">
        /// Minimum Artificial Analysis Cyber Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxCyberIndex">
        /// Maximum Artificial Analysis Cyber Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minOpennessIndex">
        /// Minimum Artificial Analysis Openness Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxOpennessIndex">
        /// Maximum Artificial Analysis Openness Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minMultilingualIndex">
        /// Minimum Artificial Analysis Multilingual Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxMultilingualIndex">
        /// Maximum Artificial Analysis Multilingual Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minDecisionIndex">
        /// Minimum Artificial Analysis Decision Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxDecisionIndex">
        /// Maximum Artificial Analysis Decision Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minCodingAgentIndex">
        /// Minimum Artificial Analysis Coding Agent Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxCodingAgentIndex">
        /// Maximum Artificial Analysis Coding Agent Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minToolSuccessRate">
        /// Minimum tool-calling success rate, as a fraction in [0, 1] (e.g. 0.9 = 90% of requests finishing with a tool_calls finish reason).<br/>
        /// Example: 0.9F
        /// </param>
        /// <param name="maxToolSuccessRate">
        /// Maximum tool-calling success rate, as a fraction in [0, 1].<br/>
        /// Example: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::OpenRouter.ModelsListResponse> ListAsync(
            int? offset = default,
            int? limit = default,
            global::OpenRouter.GetModelsCategory? category = default,
            string? supportedParameters = default,
            string? outputModalities = default,
            global::OpenRouter.GetModelsSort? sort = default,
            string? q = default,
            string? inputModalities = default,
            string? endpoints = default,
            int? context = default,
            double? minPrice = default,
            double? maxPrice = default,
            string? arch = default,
            string? modelAuthors = default,
            string? providers = default,
            global::OpenRouter.GetModelsDistillable? distillable = default,
            global::OpenRouter.GetModelsZdr? zdr = default,
            global::OpenRouter.GetModelsRegion? region = default,
            double? minOutputPrice = default,
            double? maxOutputPrice = default,
            int? minAgeDays = default,
            int? maxAgeDays = default,
            double? minIntelligenceIndex = default,
            double? maxIntelligenceIndex = default,
            double? minCodingIndex = default,
            double? maxCodingIndex = default,
            double? minAgenticIndex = default,
            double? maxAgenticIndex = default,
            double? minFinanceAndAccountingIndex = default,
            double? maxFinanceAndAccountingIndex = default,
            double? minStrategyAndOpsIndex = default,
            double? maxStrategyAndOpsIndex = default,
            double? minLegalIndex = default,
            double? maxLegalIndex = default,
            double? minHealthcareAndMedicalIndex = default,
            double? maxHealthcareAndMedicalIndex = default,
            double? minEngineeringIndex = default,
            double? maxEngineeringIndex = default,
            double? minEconomicsIndex = default,
            double? maxEconomicsIndex = default,
            double? minCyberIndex = default,
            double? maxCyberIndex = default,
            double? minOpennessIndex = default,
            double? maxOpennessIndex = default,
            double? minMultilingualIndex = default,
            double? maxMultilingualIndex = default,
            double? minDecisionIndex = default,
            double? maxDecisionIndex = default,
            double? minCodingAgentIndex = default,
            double? maxCodingAgentIndex = default,
            double? minToolSuccessRate = default,
            double? maxToolSuccessRate = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await ListAsResponseAsync(
                offset: offset,
                limit: limit,
                category: category,
                supportedParameters: supportedParameters,
                outputModalities: outputModalities,
                sort: sort,
                q: q,
                inputModalities: inputModalities,
                endpoints: endpoints,
                context: context,
                minPrice: minPrice,
                maxPrice: maxPrice,
                arch: arch,
                modelAuthors: modelAuthors,
                providers: providers,
                distillable: distillable,
                zdr: zdr,
                region: region,
                minOutputPrice: minOutputPrice,
                maxOutputPrice: maxOutputPrice,
                minAgeDays: minAgeDays,
                maxAgeDays: maxAgeDays,
                minIntelligenceIndex: minIntelligenceIndex,
                maxIntelligenceIndex: maxIntelligenceIndex,
                minCodingIndex: minCodingIndex,
                maxCodingIndex: maxCodingIndex,
                minAgenticIndex: minAgenticIndex,
                maxAgenticIndex: maxAgenticIndex,
                minFinanceAndAccountingIndex: minFinanceAndAccountingIndex,
                maxFinanceAndAccountingIndex: maxFinanceAndAccountingIndex,
                minStrategyAndOpsIndex: minStrategyAndOpsIndex,
                maxStrategyAndOpsIndex: maxStrategyAndOpsIndex,
                minLegalIndex: minLegalIndex,
                maxLegalIndex: maxLegalIndex,
                minHealthcareAndMedicalIndex: minHealthcareAndMedicalIndex,
                maxHealthcareAndMedicalIndex: maxHealthcareAndMedicalIndex,
                minEngineeringIndex: minEngineeringIndex,
                maxEngineeringIndex: maxEngineeringIndex,
                minEconomicsIndex: minEconomicsIndex,
                maxEconomicsIndex: maxEconomicsIndex,
                minCyberIndex: minCyberIndex,
                maxCyberIndex: maxCyberIndex,
                minOpennessIndex: minOpennessIndex,
                maxOpennessIndex: maxOpennessIndex,
                minMultilingualIndex: minMultilingualIndex,
                maxMultilingualIndex: maxMultilingualIndex,
                minDecisionIndex: minDecisionIndex,
                maxDecisionIndex: maxDecisionIndex,
                minCodingAgentIndex: minCodingAgentIndex,
                maxCodingAgentIndex: maxCodingAgentIndex,
                minToolSuccessRate: minToolSuccessRate,
                maxToolSuccessRate: maxToolSuccessRate,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// List all models and their properties<br/>
        /// Lists the models available to the caller with their pricing, context length, modalities, and supported parameters, plus presets when the caller is authenticated. An unfiltered call returns every text-output model (often several hundred KB of JSON or more; set `output_modalities` to list models with other outputs); use `limit` and `offset` to cap the result and filters such as `q`, `output_modalities`, `input_modalities`, or `supported_parameters` to narrow it (`sort` only reorders), or call `GET /api/v1/model/{author}/{slug}` to inspect a single catalog model. `category` is a usage shortlist, not a catalog filter: it returns only the top 20 models in that category by past-week token usage, never presets, and cannot be combined with `limit`, `offset`, or `supported_parameters`.
        /// </summary>
        /// <param name="offset">
        /// Number of records to skip for pagination. When both offset and limit are omitted, the full list is returned<br/>
        /// Default Value: 0<br/>
        /// Example: 0
        /// </param>
        /// <param name="limit">
        /// Maximum number of records to return (max 1000). When both offset and limit are omitted, the full list is returned<br/>
        /// Default Value: 500<br/>
        /// Example: 500
        /// </param>
        /// <param name="category">
        /// Filter models by use case category<br/>
        /// Example: programming
        /// </param>
        /// <param name="supportedParameters">
        /// Filter models by supported parameter (comma-separated)<br/>
        /// Example: temperature
        /// </param>
        /// <param name="outputModalities">
        /// Filter models by output modality. Accepts a comma-separated list of modalities (text, image, embeddings, audio, video, rerank, decisions, speech, transcription) or "all" to include all models. Defaults to "text".<br/>
        /// Example: text
        /// </param>
        /// <param name="sort">
        /// Sort the returned models server-side. Prefer this over fetching the full list and sorting client-side. Options: pricing-low-to-high, pricing-high-to-low (average prompt/completion price), context-high-to-low (context length), throughput-high-to-low, latency-low-to-high (recent median performance), most-popular, top-weekly (tokens processed in the last week), newest (creation date), &lt;index&gt;-high-to-low for each Artificial Analysis index (the coding and agentic sorts are deprecated: Artificial Analysis has retired those indexes, so they order by canonical slug and variant alone), design-arena-elo-high-to-low (best Design Arena ELO across arenas). Models without a score for the chosen benchmark are placed last. The decision sort ranks decision models, so pass output_modalities=decisions or all with it. When omitted, the existing default ordering is preserved.<br/>
        /// Example: newest
        /// </param>
        /// <param name="q">
        /// Free-text search by model name or slug.<br/>
        /// Example: gpt-4
        /// </param>
        /// <param name="inputModalities">
        /// Filter models by input modality. Comma-separated list of: text, image, audio, file.<br/>
        /// Example: text,image
        /// </param>
        /// <param name="endpoints">
        /// Filter models by the request API paths they serve, as listed in each model's `endpoints` field. Comma-separated; a model must serve every listed path. Valid values: /api/v1/chat/completions, /api/v1/completions, /api/v1/messages, /api/v1/responses, /api/v1/embeddings, /api/v1/rerank, /api/v1/decisions, /api/alpha/extractions, /api/v1/videos, /api/v1/audio/speech, /api/v1/audio/transcriptions, /api/v1/images, /api/v1/batches. Alias paths (/api/alpha/decisions, /api/v1/images/generations) are also accepted and match their documented path. When set without `output_modalities`, models of every output modality are considered (the companion `/api/alpha/extractions` route is served by text and decisions models alike).<br/>
        /// Example: /api/alpha/extractions
        /// </param>
        /// <param name="context">
        /// Minimum context length (tokens). Models with smaller context are excluded.<br/>
        /// Example: 128000
        /// </param>
        /// <param name="minPrice">
        /// Minimum prompt price in $/M tokens.<br/>
        /// Example: 0
        /// </param>
        /// <param name="maxPrice">
        /// Maximum prompt price in $/M tokens.<br/>
        /// Example: 10
        /// </param>
        /// <param name="arch">
        /// Filter models by architecture/model family (e.g. GPT, Claude, Gemini, Llama).<br/>
        /// Example: GPT
        /// </param>
        /// <param name="modelAuthors">
        /// Filter models by the organization that created the model. Comma-separated list of author slugs.<br/>
        /// Example: openai,anthropic
        /// </param>
        /// <param name="providers">
        /// Filter models by hosting provider. Comma-separated list of provider names.<br/>
        /// Example: OpenAI,Anthropic
        /// </param>
        /// <param name="distillable">
        /// Filter by distillation capability. "true" returns only distillable models, "false" excludes them.<br/>
        /// Example: true
        /// </param>
        /// <param name="zdr">
        /// Filter to models with zero data retention endpoints. "true" includes Safety Retention endpoints, which may keep safety-flagged prompts for abuse monitoring; "strict" excludes them. Combined with `region`, a single endpoint must be both ZDR and in that region.<br/>
        /// Example: true
        /// </param>
        /// <param name="region">
        /// Filter to models with endpoints in the given data region ("eu" or "us").<br/>
        /// Example: eu
        /// </param>
        /// <param name="minOutputPrice">
        /// Minimum completion (output) price in $/M tokens.<br/>
        /// Example: 0
        /// </param>
        /// <param name="maxOutputPrice">
        /// Maximum completion (output) price in $/M tokens.<br/>
        /// Example: 10
        /// </param>
        /// <param name="minAgeDays">
        /// Minimum model age in days since its creation date.<br/>
        /// Example: 0
        /// </param>
        /// <param name="maxAgeDays">
        /// Maximum model age in days since its creation date.<br/>
        /// Example: 90
        /// </param>
        /// <param name="minIntelligenceIndex">
        /// Minimum Artificial Analysis Intelligence Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxIntelligenceIndex">
        /// Maximum Artificial Analysis Intelligence Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minCodingIndex">
        /// Deprecated: Artificial Analysis has retired its Coding Index; no model has a score, so this matches no model.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxCodingIndex">
        /// Deprecated: Artificial Analysis has retired its Coding Index; no model has a score, so this matches no model.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minAgenticIndex">
        /// Deprecated: Artificial Analysis has retired its Agentic Index; no model has a score, so this matches no model.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxAgenticIndex">
        /// Deprecated: Artificial Analysis has retired its Agentic Index; no model has a score, so this matches no model.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minFinanceAndAccountingIndex">
        /// Minimum Artificial Analysis Finance &amp; Accounting Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxFinanceAndAccountingIndex">
        /// Maximum Artificial Analysis Finance &amp; Accounting Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minStrategyAndOpsIndex">
        /// Minimum Artificial Analysis Strategy &amp; Ops Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxStrategyAndOpsIndex">
        /// Maximum Artificial Analysis Strategy &amp; Ops Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minLegalIndex">
        /// Minimum Artificial Analysis Legal Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxLegalIndex">
        /// Maximum Artificial Analysis Legal Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minHealthcareAndMedicalIndex">
        /// Minimum Artificial Analysis Healthcare &amp; Medical Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxHealthcareAndMedicalIndex">
        /// Maximum Artificial Analysis Healthcare &amp; Medical Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minEngineeringIndex">
        /// Minimum Artificial Analysis Engineering Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxEngineeringIndex">
        /// Maximum Artificial Analysis Engineering Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minEconomicsIndex">
        /// Minimum Artificial Analysis Economics Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxEconomicsIndex">
        /// Maximum Artificial Analysis Economics Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minCyberIndex">
        /// Minimum Artificial Analysis Cyber Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxCyberIndex">
        /// Maximum Artificial Analysis Cyber Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minOpennessIndex">
        /// Minimum Artificial Analysis Openness Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxOpennessIndex">
        /// Maximum Artificial Analysis Openness Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minMultilingualIndex">
        /// Minimum Artificial Analysis Multilingual Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxMultilingualIndex">
        /// Maximum Artificial Analysis Multilingual Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minDecisionIndex">
        /// Minimum Artificial Analysis Decision Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxDecisionIndex">
        /// Maximum Artificial Analysis Decision Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minCodingAgentIndex">
        /// Minimum Artificial Analysis Coding Agent Index score (0-100); unscored models are excluded.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxCodingAgentIndex">
        /// Maximum Artificial Analysis Coding Agent Index score (0-100); unscored models are excluded.<br/>
        /// Example: 100
        /// </param>
        /// <param name="minToolSuccessRate">
        /// Minimum tool-calling success rate, as a fraction in [0, 1] (e.g. 0.9 = 90% of requests finishing with a tool_calls finish reason).<br/>
        /// Example: 0.9F
        /// </param>
        /// <param name="maxToolSuccessRate">
        /// Maximum tool-calling success rate, as a fraction in [0, 1].<br/>
        /// Example: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ModelsListResponse>> ListAsResponseAsync(
            int? offset = default,
            int? limit = default,
            global::OpenRouter.GetModelsCategory? category = default,
            string? supportedParameters = default,
            string? outputModalities = default,
            global::OpenRouter.GetModelsSort? sort = default,
            string? q = default,
            string? inputModalities = default,
            string? endpoints = default,
            int? context = default,
            double? minPrice = default,
            double? maxPrice = default,
            string? arch = default,
            string? modelAuthors = default,
            string? providers = default,
            global::OpenRouter.GetModelsDistillable? distillable = default,
            global::OpenRouter.GetModelsZdr? zdr = default,
            global::OpenRouter.GetModelsRegion? region = default,
            double? minOutputPrice = default,
            double? maxOutputPrice = default,
            int? minAgeDays = default,
            int? maxAgeDays = default,
            double? minIntelligenceIndex = default,
            double? maxIntelligenceIndex = default,
            double? minCodingIndex = default,
            double? maxCodingIndex = default,
            double? minAgenticIndex = default,
            double? maxAgenticIndex = default,
            double? minFinanceAndAccountingIndex = default,
            double? maxFinanceAndAccountingIndex = default,
            double? minStrategyAndOpsIndex = default,
            double? maxStrategyAndOpsIndex = default,
            double? minLegalIndex = default,
            double? maxLegalIndex = default,
            double? minHealthcareAndMedicalIndex = default,
            double? maxHealthcareAndMedicalIndex = default,
            double? minEngineeringIndex = default,
            double? maxEngineeringIndex = default,
            double? minEconomicsIndex = default,
            double? maxEconomicsIndex = default,
            double? minCyberIndex = default,
            double? maxCyberIndex = default,
            double? minOpennessIndex = default,
            double? maxOpennessIndex = default,
            double? minMultilingualIndex = default,
            double? maxMultilingualIndex = default,
            double? minDecisionIndex = default,
            double? maxDecisionIndex = default,
            double? minCodingAgentIndex = default,
            double? maxCodingAgentIndex = default,
            double? minToolSuccessRate = default,
            double? maxToolSuccessRate = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareListArguments(
                httpClient: HttpClient,
                offset: ref offset,
                limit: ref limit,
                category: ref category,
                supportedParameters: ref supportedParameters,
                outputModalities: ref outputModalities,
                sort: ref sort,
                q: ref q,
                inputModalities: ref inputModalities,
                endpoints: ref endpoints,
                context: ref context,
                minPrice: ref minPrice,
                maxPrice: ref maxPrice,
                arch: ref arch,
                modelAuthors: ref modelAuthors,
                providers: ref providers,
                distillable: ref distillable,
                zdr: ref zdr,
                region: ref region,
                minOutputPrice: ref minOutputPrice,
                maxOutputPrice: ref maxOutputPrice,
                minAgeDays: ref minAgeDays,
                maxAgeDays: ref maxAgeDays,
                minIntelligenceIndex: ref minIntelligenceIndex,
                maxIntelligenceIndex: ref maxIntelligenceIndex,
                minCodingIndex: ref minCodingIndex,
                maxCodingIndex: ref maxCodingIndex,
                minAgenticIndex: ref minAgenticIndex,
                maxAgenticIndex: ref maxAgenticIndex,
                minFinanceAndAccountingIndex: ref minFinanceAndAccountingIndex,
                maxFinanceAndAccountingIndex: ref maxFinanceAndAccountingIndex,
                minStrategyAndOpsIndex: ref minStrategyAndOpsIndex,
                maxStrategyAndOpsIndex: ref maxStrategyAndOpsIndex,
                minLegalIndex: ref minLegalIndex,
                maxLegalIndex: ref maxLegalIndex,
                minHealthcareAndMedicalIndex: ref minHealthcareAndMedicalIndex,
                maxHealthcareAndMedicalIndex: ref maxHealthcareAndMedicalIndex,
                minEngineeringIndex: ref minEngineeringIndex,
                maxEngineeringIndex: ref maxEngineeringIndex,
                minEconomicsIndex: ref minEconomicsIndex,
                maxEconomicsIndex: ref maxEconomicsIndex,
                minCyberIndex: ref minCyberIndex,
                maxCyberIndex: ref maxCyberIndex,
                minOpennessIndex: ref minOpennessIndex,
                maxOpennessIndex: ref maxOpennessIndex,
                minMultilingualIndex: ref minMultilingualIndex,
                maxMultilingualIndex: ref maxMultilingualIndex,
                minDecisionIndex: ref minDecisionIndex,
                maxDecisionIndex: ref maxDecisionIndex,
                minCodingAgentIndex: ref minCodingAgentIndex,
                maxCodingAgentIndex: ref maxCodingAgentIndex,
                minToolSuccessRate: ref minToolSuccessRate,
                maxToolSuccessRate: ref maxToolSuccessRate);


            var __authorizations = global::OpenRouter.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ListSecurityRequirements,
                operationName: "ListAsync");

            using var __timeoutCancellationTokenSource = global::OpenRouter.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::OpenRouter.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::OpenRouter.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::OpenRouter.PathBuilder(
                                path: "/models",
                                baseUri: HttpClient.BaseAddress ?? new global::System.Uri("https://openrouter.ai/api/v1", global::System.UriKind.RelativeOrAbsolute));
                            __pathBuilder
                                .AddOptionalParameter("offset", offset?.ToString())
                                .AddOptionalParameter("limit", limit?.ToString())
                                .AddOptionalParameter("category", category?.ToValueString())
                                .AddOptionalParameter("supported_parameters", supportedParameters)
                                .AddOptionalParameter("output_modalities", outputModalities)
                                .AddOptionalParameter("sort", sort?.ToValueString())
                                .AddOptionalParameter("q", q)
                                .AddOptionalParameter("input_modalities", inputModalities)
                                .AddOptionalParameter("endpoints", endpoints)
                                .AddOptionalParameter("context", context?.ToString())
                                .AddOptionalParameter("min_price", minPrice?.ToString())
                                .AddOptionalParameter("max_price", maxPrice?.ToString())
                                .AddOptionalParameter("arch", arch)
                                .AddOptionalParameter("model_authors", modelAuthors)
                                .AddOptionalParameter("providers", providers)
                                .AddOptionalParameter("distillable", distillable?.ToValueString())
                                .AddOptionalParameter("zdr", zdr?.ToValueString())
                                .AddOptionalParameter("region", region?.ToValueString())
                                .AddOptionalParameter("min_output_price", minOutputPrice?.ToString())
                                .AddOptionalParameter("max_output_price", maxOutputPrice?.ToString())
                                .AddOptionalParameter("min_age_days", minAgeDays?.ToString())
                                .AddOptionalParameter("max_age_days", maxAgeDays?.ToString())
                                .AddOptionalParameter("min_intelligence_index", minIntelligenceIndex?.ToString())
                                .AddOptionalParameter("max_intelligence_index", maxIntelligenceIndex?.ToString())
                                .AddOptionalParameter("min_coding_index", minCodingIndex?.ToString())
                                .AddOptionalParameter("max_coding_index", maxCodingIndex?.ToString())
                                .AddOptionalParameter("min_agentic_index", minAgenticIndex?.ToString())
                                .AddOptionalParameter("max_agentic_index", maxAgenticIndex?.ToString())
                                .AddOptionalParameter("min_finance_and_accounting_index", minFinanceAndAccountingIndex?.ToString())
                                .AddOptionalParameter("max_finance_and_accounting_index", maxFinanceAndAccountingIndex?.ToString())
                                .AddOptionalParameter("min_strategy_and_ops_index", minStrategyAndOpsIndex?.ToString())
                                .AddOptionalParameter("max_strategy_and_ops_index", maxStrategyAndOpsIndex?.ToString())
                                .AddOptionalParameter("min_legal_index", minLegalIndex?.ToString())
                                .AddOptionalParameter("max_legal_index", maxLegalIndex?.ToString())
                                .AddOptionalParameter("min_healthcare_and_medical_index", minHealthcareAndMedicalIndex?.ToString())
                                .AddOptionalParameter("max_healthcare_and_medical_index", maxHealthcareAndMedicalIndex?.ToString())
                                .AddOptionalParameter("min_engineering_index", minEngineeringIndex?.ToString())
                                .AddOptionalParameter("max_engineering_index", maxEngineeringIndex?.ToString())
                                .AddOptionalParameter("min_economics_index", minEconomicsIndex?.ToString())
                                .AddOptionalParameter("max_economics_index", maxEconomicsIndex?.ToString())
                                .AddOptionalParameter("min_cyber_index", minCyberIndex?.ToString())
                                .AddOptionalParameter("max_cyber_index", maxCyberIndex?.ToString())
                                .AddOptionalParameter("min_openness_index", minOpennessIndex?.ToString())
                                .AddOptionalParameter("max_openness_index", maxOpennessIndex?.ToString())
                                .AddOptionalParameter("min_multilingual_index", minMultilingualIndex?.ToString())
                                .AddOptionalParameter("max_multilingual_index", maxMultilingualIndex?.ToString())
                                .AddOptionalParameter("min_decision_index", minDecisionIndex?.ToString())
                                .AddOptionalParameter("max_decision_index", maxDecisionIndex?.ToString())
                                .AddOptionalParameter("min_coding_agent_index", minCodingAgentIndex?.ToString())
                                .AddOptionalParameter("max_coding_agent_index", maxCodingAgentIndex?.ToString())
                                .AddOptionalParameter("min_tool_success_rate", minToolSuccessRate?.ToString())
                                .AddOptionalParameter("max_tool_success_rate", maxToolSuccessRate?.ToString())
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::OpenRouter.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                global::OpenRouter.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareListRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    offset: offset,
                    limit: limit,
                    category: category,
                    supportedParameters: supportedParameters,
                    outputModalities: outputModalities,
                    sort: sort,
                    q: q,
                    inputModalities: inputModalities,
                    endpoints: endpoints,
                    context: context,
                    minPrice: minPrice,
                    maxPrice: maxPrice,
                    arch: arch,
                    modelAuthors: modelAuthors,
                    providers: providers,
                    distillable: distillable,
                    zdr: zdr,
                    region: region,
                    minOutputPrice: minOutputPrice,
                    maxOutputPrice: maxOutputPrice,
                    minAgeDays: minAgeDays,
                    maxAgeDays: maxAgeDays,
                    minIntelligenceIndex: minIntelligenceIndex,
                    maxIntelligenceIndex: maxIntelligenceIndex,
                    minCodingIndex: minCodingIndex,
                    maxCodingIndex: maxCodingIndex,
                    minAgenticIndex: minAgenticIndex,
                    maxAgenticIndex: maxAgenticIndex,
                    minFinanceAndAccountingIndex: minFinanceAndAccountingIndex,
                    maxFinanceAndAccountingIndex: maxFinanceAndAccountingIndex,
                    minStrategyAndOpsIndex: minStrategyAndOpsIndex,
                    maxStrategyAndOpsIndex: maxStrategyAndOpsIndex,
                    minLegalIndex: minLegalIndex,
                    maxLegalIndex: maxLegalIndex,
                    minHealthcareAndMedicalIndex: minHealthcareAndMedicalIndex,
                    maxHealthcareAndMedicalIndex: maxHealthcareAndMedicalIndex,
                    minEngineeringIndex: minEngineeringIndex,
                    maxEngineeringIndex: maxEngineeringIndex,
                    minEconomicsIndex: minEconomicsIndex,
                    maxEconomicsIndex: maxEconomicsIndex,
                    minCyberIndex: minCyberIndex,
                    maxCyberIndex: maxCyberIndex,
                    minOpennessIndex: minOpennessIndex,
                    maxOpennessIndex: maxOpennessIndex,
                    minMultilingualIndex: minMultilingualIndex,
                    maxMultilingualIndex: maxMultilingualIndex,
                    minDecisionIndex: minDecisionIndex,
                    maxDecisionIndex: maxDecisionIndex,
                    minCodingAgentIndex: minCodingAgentIndex,
                    maxCodingAgentIndex: maxCodingAgentIndex,
                    minToolSuccessRate: minToolSuccessRate,
                    maxToolSuccessRate: maxToolSuccessRate);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::OpenRouter.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::OpenRouter.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List",
                                methodName: "ListAsync",
                                pathTemplate: "\"/models\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::OpenRouter.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::OpenRouter.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::OpenRouter.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::OpenRouter.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List",
                                methodName: "ListAsync",
                                pathTemplate: "\"/models\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::OpenRouter.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::OpenRouter.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::OpenRouter.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::OpenRouter.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::OpenRouter.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::OpenRouter.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List",
                                methodName: "ListAsync",
                                pathTemplate: "\"/models\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::OpenRouter.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessListResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::OpenRouter.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::OpenRouter.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List",
                                methodName: "ListAsync",
                                pathTemplate: "\"/models\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::OpenRouter.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::OpenRouter.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List",
                                methodName: "ListAsync",
                                pathTemplate: "\"/models\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Bad Request - Invalid request parameters or malformed input
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::OpenRouter.BadRequestResponse? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::OpenRouter.BadRequestResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::OpenRouter.BadRequestResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::OpenRouter.ApiException<global::OpenRouter.BadRequestResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unauthorized - Authentication required or invalid credentials
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::OpenRouter.UnauthorizedResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::OpenRouter.UnauthorizedResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::OpenRouter.UnauthorizedResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::OpenRouter.ApiException<global::OpenRouter.UnauthorizedResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Forbidden - Authentication successful but insufficient permissions
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::OpenRouter.ForbiddenResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::OpenRouter.ForbiddenResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::OpenRouter.ForbiddenResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::OpenRouter.ApiException<global::OpenRouter.ForbiddenResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Not Found - Resource does not exist
                            if ((int)__response.StatusCode == 404)
                            {
                                string? __content_404 = null;
                                global::System.Exception? __exception_404 = null;
                                global::OpenRouter.NotFoundResponse? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::OpenRouter.NotFoundResponse.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::OpenRouter.NotFoundResponse.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::OpenRouter.ApiException<global::OpenRouter.NotFoundResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_404 is { Length: > 0 } ? __content_404 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_404,
                                    responseBody: __content_404,
                                    responseObject: __value_404,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Request Timeout - Operation exceeded time limit
                            if ((int)__response.StatusCode == 408)
                            {
                                string? __content_408 = null;
                                global::System.Exception? __exception_408 = null;
                                global::OpenRouter.RequestTimeoutResponse? __value_408 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_408 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_408 = __content_408 is not { Length: > 0 } ? null : global::OpenRouter.RequestTimeoutResponse.FromJson(__content_408, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_408 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_408 = __content_408 is not { Length: > 0 } ? null : global::OpenRouter.RequestTimeoutResponse.FromJson(__content_408, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_408 = __ex;
                                }


                                throw global::OpenRouter.ApiException<global::OpenRouter.RequestTimeoutResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_408 is { Length: > 0 } ? __content_408 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_408,
                                    responseBody: __content_408,
                                    responseObject: __value_408,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Conflict - Resource conflict or concurrent modification
                            if ((int)__response.StatusCode == 409)
                            {
                                string? __content_409 = null;
                                global::System.Exception? __exception_409 = null;
                                global::OpenRouter.ConflictResponse? __value_409 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::OpenRouter.ConflictResponse.FromJson(__content_409, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::OpenRouter.ConflictResponse.FromJson(__content_409, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_409 = __ex;
                                }


                                throw global::OpenRouter.ApiException<global::OpenRouter.ConflictResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_409 is { Length: > 0 } ? __content_409 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_409,
                                    responseBody: __content_409,
                                    responseObject: __value_409,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Too Many Requests - Rate limit exceeded
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::OpenRouter.TooManyRequestsResponse? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::OpenRouter.TooManyRequestsResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::OpenRouter.TooManyRequestsResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::OpenRouter.ApiException<global::OpenRouter.TooManyRequestsResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Internal Server Error - Unexpected server error
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::OpenRouter.InternalServerResponse? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::OpenRouter.InternalServerResponse.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::OpenRouter.InternalServerResponse.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::OpenRouter.ApiException<global::OpenRouter.InternalServerResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Service Unavailable - Service temporarily unavailable
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::OpenRouter.ServiceUnavailableResponse? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::OpenRouter.ServiceUnavailableResponse.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::OpenRouter.ServiceUnavailableResponse.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::OpenRouter.ApiException<global::OpenRouter.ServiceUnavailableResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_503 is { Length: > 0 } ? __content_503 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_503,
                                    responseBody: __content_503,
                                    responseObject: __value_503,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessListResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::OpenRouter.ModelsListResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ModelsListResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::OpenRouter.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::OpenRouter.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::OpenRouter.ModelsListResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ModelsListResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::OpenRouter.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::OpenRouter.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
    }
}