
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Web search tool using OpenAI Responses API syntax. Automatically converted to openrouter:web_search.<br/>
    /// Example: {"type":"web_search_preview"}
    /// </summary>
    public sealed partial class ChatWebSearchShorthand
    {
        /// <summary>
        /// Set to true to let the provider's own search run on an API key with a spend limit even when OpenRouter can't cap how many searches the provider runs, as with Google Search on Gemini. Takes effect only when a workspace admin has turned on uncapped native search for `openrouter:web_search` on the workspace's Server Tools page. Without both, such a request uses Exa instead. A request can then go over the key's remaining limit by the cost of the provider's searches; the overage is billed to your credits. Ignored on keys without a spend limit and when the provider accepts a search cap.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_uncapped_native")]
        public bool? AllowUncappedNative { get; set; }

        /// <summary>
        /// Limit search results to these domains. Supported by Exa, Firecrawl, Parallel, Perplexity, and most native providers (Anthropic, OpenAI, SpaceXSI). Cannot be used with excluded_domains.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_domains")]
        public global::System.Collections.Generic.IList<string>? AllowedDomains { get; set; }

        /// <summary>
        /// Which search engine to use. "auto" (default) uses native if the provider supports it, otherwise Exa. "native" forces the provider's built-in search. "exa" forces the Exa search API. "firecrawl" uses the Firecrawl search API. "parallel" uses the Parallel search API. "perplexity" uses the Perplexity Search API (raw ranked results).<br/>
        /// Example: auto
        /// </summary>
        /// <example>auto</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.WebSearchEngineEnumJsonConverter))]
        public global::OpenRouter.WebSearchEngineEnum? Engine { get; set; }

        /// <summary>
        /// Alias of `excluded_domains`, matching the name the `web` plugin uses. Cannot be set together with `excluded_domains`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exclude_domains")]
        public global::System.Collections.Generic.IList<string>? ExcludeDomains { get; set; }

        /// <summary>
        /// Exclude search results from these domains. Supported by Exa, Firecrawl, Parallel, Perplexity, Anthropic, OpenAI, and SpaceXSI. Cannot be used with allowed_domains.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("excluded_domains")]
        public global::System.Collections.Generic.IList<string>? ExcludedDomains { get; set; }

        /// <summary>
        /// Alias of `allowed_domains`, matching the name the `web` plugin uses. Cannot be set together with `allowed_domains`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_domains")]
        public global::System.Collections.Generic.IList<string>? IncludeDomains { get; set; }

        /// <summary>
        /// Exact maximum number of characters of content per search result. Applies to the Exa, Parallel, and Perplexity engines; ignored with native provider search and Firecrawl. For Exa, caps highlight content per result. For Parallel, caps excerpt content per result (default 1,500 when omitted). For Perplexity, maps to the native `max_tokens_per_page` parameter (converted from characters to tokens) and trims the response to the exact character cap. When both `max_characters` and `search_context_size` are set, `max_characters` takes precedence. When omitted, falls back to `search_context_size` mapping (Exa) or engine defaults (Parallel, Perplexity).<br/>
        /// Example: 2000
        /// </summary>
        /// <example>2000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_characters")]
        public int? MaxCharacters { get; set; }

        /// <summary>
        /// Maximum number of search results to return per search call. Defaults to 5. Applies to Exa, Firecrawl, Parallel, and Perplexity engines; ignored with native provider search. Perplexity supports a maximum of 20; values above 20 are clamped.<br/>
        /// Example: 5
        /// </summary>
        /// <example>5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_results")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Maximum total number of search results across all search calls in a single request. Once this limit is reached, the tool will stop returning new results. Useful for controlling cost and context size in agentic loops. Defaults to 50 when not specified.<br/>
        /// Example: 50
        /// </summary>
        /// <example>50</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_total_results")]
        public int? MaxTotalResults { get; set; }

        /// <summary>
        /// Maximum number of web searches the model may perform in a single request. Once reached, further search calls return an error result instead of executing. Applies to the Exa, Firecrawl, Parallel, and Perplexity engines. With native provider search, forwarded only to Anthropic (as `max_uses`); other native search providers have no equivalent parameter and ignore it.<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_uses")]
        public int? MaxUses { get; set; }

        /// <summary>
        /// Engine-native search mode. Exa supports instant, fast, auto (default), deep-lite, deep, and deep-reasoning. Parallel supports turbo, fast, basic (default), and advanced. Modes unsupported by the selected engine are ignored.<br/>
        /// Example: auto
        /// </summary>
        /// <example>auto</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.WebSearchModeJsonConverter))]
        public global::OpenRouter.WebSearchMode? Mode { get; set; }

        /// <summary>
        /// Example: {"max_results":5,"search_context_size":"medium"}
        /// </summary>
        /// <example>{"max_results":5,"search_context_size":"medium"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("parameters")]
        public global::OpenRouter.WebSearchConfig? Parameters { get; set; }

        /// <summary>
        /// How much context to retrieve per result. Applies to Exa, Parallel, and Perplexity engines; ignored with native provider search and Firecrawl. For Exa, pins a fixed per-result character cap (low=5,000, medium=15,000, high=30,000); when omitted, Exa picks an adaptive size per query and document (typically ~2,000–4,000 characters per result). For Parallel, controls the total characters across all results; when omitted, Parallel uses its own default size. For Perplexity, maps directly to the Search API's native search_context_size parameter. Overridden by `max_characters` when both are set.<br/>
        /// Example: medium
        /// </summary>
        /// <example>medium</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("search_context_size")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.SearchQualityLevelJsonConverter))]
        public global::OpenRouter.SearchQualityLevel? SearchContextSize { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ChatWebSearchShorthandTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ChatWebSearchShorthandType Type { get; set; }

        /// <summary>
        /// Approximate user location for location-biased results.<br/>
        /// Example: {"city":"San Francisco","country":"US","region":"California","timezone":"America/Los_Angeles","type":"approximate"}
        /// </summary>
        /// <example>{"city":"San Francisco","country":"US","region":"California","timezone":"America/Los_Angeles","type":"approximate"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_location")]
        public global::OpenRouter.WebSearchUserLocationServerTool? UserLocation { get; set; }

        /// <summary>
        /// Enable SpaceXSI X (Twitter) search alongside native web search, with optional filters. Only applies to SpaceXSI endpoints with native search; omit to search the web only. X search is billed separately by SpaceXSI, per post and per user profile fetched.<br/>
        /// Example: {"allowed_x_handles":["OpenRouterAI"],"from_date":"2025-01-01"}
        /// </summary>
        /// <example>{"allowed_x_handles":["OpenRouterAI"],"from_date":"2025-01-01"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("x_search")]
        public global::OpenRouter.XSearchOptions? XSearch { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatWebSearchShorthand" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="allowUncappedNative">
        /// Set to true to let the provider's own search run on an API key with a spend limit even when OpenRouter can't cap how many searches the provider runs, as with Google Search on Gemini. Takes effect only when a workspace admin has turned on uncapped native search for `openrouter:web_search` on the workspace's Server Tools page. Without both, such a request uses Exa instead. A request can then go over the key's remaining limit by the cost of the provider's searches; the overage is billed to your credits. Ignored on keys without a spend limit and when the provider accepts a search cap.<br/>
        /// Example: true
        /// </param>
        /// <param name="allowedDomains">
        /// Limit search results to these domains. Supported by Exa, Firecrawl, Parallel, Perplexity, and most native providers (Anthropic, OpenAI, SpaceXSI). Cannot be used with excluded_domains.
        /// </param>
        /// <param name="engine">
        /// Which search engine to use. "auto" (default) uses native if the provider supports it, otherwise Exa. "native" forces the provider's built-in search. "exa" forces the Exa search API. "firecrawl" uses the Firecrawl search API. "parallel" uses the Parallel search API. "perplexity" uses the Perplexity Search API (raw ranked results).<br/>
        /// Example: auto
        /// </param>
        /// <param name="excludeDomains">
        /// Alias of `excluded_domains`, matching the name the `web` plugin uses. Cannot be set together with `excluded_domains`.
        /// </param>
        /// <param name="excludedDomains">
        /// Exclude search results from these domains. Supported by Exa, Firecrawl, Parallel, Perplexity, Anthropic, OpenAI, and SpaceXSI. Cannot be used with allowed_domains.
        /// </param>
        /// <param name="includeDomains">
        /// Alias of `allowed_domains`, matching the name the `web` plugin uses. Cannot be set together with `allowed_domains`.
        /// </param>
        /// <param name="maxCharacters">
        /// Exact maximum number of characters of content per search result. Applies to the Exa, Parallel, and Perplexity engines; ignored with native provider search and Firecrawl. For Exa, caps highlight content per result. For Parallel, caps excerpt content per result (default 1,500 when omitted). For Perplexity, maps to the native `max_tokens_per_page` parameter (converted from characters to tokens) and trims the response to the exact character cap. When both `max_characters` and `search_context_size` are set, `max_characters` takes precedence. When omitted, falls back to `search_context_size` mapping (Exa) or engine defaults (Parallel, Perplexity).<br/>
        /// Example: 2000
        /// </param>
        /// <param name="maxResults">
        /// Maximum number of search results to return per search call. Defaults to 5. Applies to Exa, Firecrawl, Parallel, and Perplexity engines; ignored with native provider search. Perplexity supports a maximum of 20; values above 20 are clamped.<br/>
        /// Example: 5
        /// </param>
        /// <param name="maxTotalResults">
        /// Maximum total number of search results across all search calls in a single request. Once this limit is reached, the tool will stop returning new results. Useful for controlling cost and context size in agentic loops. Defaults to 50 when not specified.<br/>
        /// Example: 50
        /// </param>
        /// <param name="maxUses">
        /// Maximum number of web searches the model may perform in a single request. Once reached, further search calls return an error result instead of executing. Applies to the Exa, Firecrawl, Parallel, and Perplexity engines. With native provider search, forwarded only to Anthropic (as `max_uses`); other native search providers have no equivalent parameter and ignore it.<br/>
        /// Example: 3
        /// </param>
        /// <param name="mode">
        /// Engine-native search mode. Exa supports instant, fast, auto (default), deep-lite, deep, and deep-reasoning. Parallel supports turbo, fast, basic (default), and advanced. Modes unsupported by the selected engine are ignored.<br/>
        /// Example: auto
        /// </param>
        /// <param name="parameters">
        /// Example: {"max_results":5,"search_context_size":"medium"}
        /// </param>
        /// <param name="searchContextSize">
        /// How much context to retrieve per result. Applies to Exa, Parallel, and Perplexity engines; ignored with native provider search and Firecrawl. For Exa, pins a fixed per-result character cap (low=5,000, medium=15,000, high=30,000); when omitted, Exa picks an adaptive size per query and document (typically ~2,000–4,000 characters per result). For Parallel, controls the total characters across all results; when omitted, Parallel uses its own default size. For Perplexity, maps directly to the Search API's native search_context_size parameter. Overridden by `max_characters` when both are set.<br/>
        /// Example: medium
        /// </param>
        /// <param name="userLocation">
        /// Approximate user location for location-biased results.<br/>
        /// Example: {"city":"San Francisco","country":"US","region":"California","timezone":"America/Los_Angeles","type":"approximate"}
        /// </param>
        /// <param name="xSearch">
        /// Enable SpaceXSI X (Twitter) search alongside native web search, with optional filters. Only applies to SpaceXSI endpoints with native search; omit to search the web only. X search is billed separately by SpaceXSI, per post and per user profile fetched.<br/>
        /// Example: {"allowed_x_handles":["OpenRouterAI"],"from_date":"2025-01-01"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatWebSearchShorthand(
            global::OpenRouter.ChatWebSearchShorthandType type,
            bool? allowUncappedNative,
            global::System.Collections.Generic.IList<string>? allowedDomains,
            global::OpenRouter.WebSearchEngineEnum? engine,
            global::System.Collections.Generic.IList<string>? excludeDomains,
            global::System.Collections.Generic.IList<string>? excludedDomains,
            global::System.Collections.Generic.IList<string>? includeDomains,
            int? maxCharacters,
            int? maxResults,
            int? maxTotalResults,
            int? maxUses,
            global::OpenRouter.WebSearchMode? mode,
            global::OpenRouter.WebSearchConfig? parameters,
            global::OpenRouter.SearchQualityLevel? searchContextSize,
            global::OpenRouter.WebSearchUserLocationServerTool? userLocation,
            global::OpenRouter.XSearchOptions? xSearch)
        {
            this.AllowUncappedNative = allowUncappedNative;
            this.AllowedDomains = allowedDomains;
            this.Engine = engine;
            this.ExcludeDomains = excludeDomains;
            this.ExcludedDomains = excludedDomains;
            this.IncludeDomains = includeDomains;
            this.MaxCharacters = maxCharacters;
            this.MaxResults = maxResults;
            this.MaxTotalResults = maxTotalResults;
            this.MaxUses = maxUses;
            this.Mode = mode;
            this.Parameters = parameters;
            this.SearchContextSize = searchContextSize;
            this.Type = type;
            this.UserLocation = userLocation;
            this.XSearch = xSearch;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatWebSearchShorthand" /> class.
        /// </summary>
        public ChatWebSearchShorthand()
        {
        }

    }
}