
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchResultResponseBodyVariant1
    {
        /// <summary>
        /// Beta. The result of the alignment plugin for this request; the shape may change.<br/>
        /// Example: {"calls":[{"call":1,"outcome":"allowed","rules":[{"applicable":true,"broken":false,"probability":0.04}]}]}
        /// </summary>
        /// <example>{"calls":[{"call":1,"outcome":"allowed","rules":[{"applicable":true,"broken":false,"probability":0.04}]}]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("alignment")]
        public global::OpenRouter.Alignment? Alignment { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choices")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.BatchResultResponseBodyVariant1Choice> Choices { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Created { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("debug")]
        public global::OpenRouter.BatchResultResponseBodyVariant1Debug? Debug { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.BatchResultResponseBodyVariant1ObjectJsonConverter))]
        public global::OpenRouter.BatchResultResponseBodyVariant1Object Object { get; set; }

        /// <summary>
        /// Example: {"attempt":1,"endpoints":{"available":[{"model":"openai/gpt-4o","provider":"OpenAI","selected":true}],"total":1},"generation_time":2016,"is_byok":false,"region":"iad","requested":"openai/gpt-4o","strategy":"direct","summary":"available=1, selected=OpenAI"}
        /// </summary>
        /// <example>{"attempt":1,"endpoints":{"available":[{"model":"openai/gpt-4o","provider":"OpenAI","selected":true}],"total":1},"generation_time":2016,"is_byok":false,"region":"iad","requested":"openai/gpt-4o","strategy":"direct","summary":"available=1, selected=OpenAI"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("openrouter_metadata")]
        public global::OpenRouter.OpenRouterMetadata? OpenrouterMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// The safeguard verdict for each client tool call of this response: OpenRouter Armor's, or the provider's own server-side safeguard results when it evaluated them. Present whenever a safeguard evaluated the response (even when nothing was flagged). Independent of the `openrouter_metadata` opt-in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safeguard_results")]
        public global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.AnthropicSafeguardResult, global::OpenRouter.ArmorSafeguardResult>>? SafeguardResults { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tier")]
        public string? ServiceTier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_fingerprint")]
        public string? SystemFingerprint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::OpenRouter.BatchResultResponseBodyVariant1Usage? Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant1" /> class.
        /// </summary>
        /// <param name="choices"></param>
        /// <param name="created"></param>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <param name="alignment">
        /// Beta. The result of the alignment plugin for this request; the shape may change.<br/>
        /// Example: {"calls":[{"call":1,"outcome":"allowed","rules":[{"applicable":true,"broken":false,"probability":0.04}]}]}
        /// </param>
        /// <param name="debug"></param>
        /// <param name="object"></param>
        /// <param name="openrouterMetadata">
        /// Example: {"attempt":1,"endpoints":{"available":[{"model":"openai/gpt-4o","provider":"OpenAI","selected":true}],"total":1},"generation_time":2016,"is_byok":false,"region":"iad","requested":"openai/gpt-4o","strategy":"direct","summary":"available=1, selected=OpenAI"}
        /// </param>
        /// <param name="provider"></param>
        /// <param name="safeguardResults">
        /// The safeguard verdict for each client tool call of this response: OpenRouter Armor's, or the provider's own server-side safeguard results when it evaluated them. Present whenever a safeguard evaluated the response (even when nothing was flagged). Independent of the `openrouter_metadata` opt-in.
        /// </param>
        /// <param name="serviceTier"></param>
        /// <param name="systemFingerprint"></param>
        /// <param name="usage"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchResultResponseBodyVariant1(
            global::System.Collections.Generic.IList<global::OpenRouter.BatchResultResponseBodyVariant1Choice> choices,
            int created,
            string id,
            string model,
            global::OpenRouter.Alignment? alignment,
            global::OpenRouter.BatchResultResponseBodyVariant1Debug? debug,
            global::OpenRouter.BatchResultResponseBodyVariant1Object @object,
            global::OpenRouter.OpenRouterMetadata? openrouterMetadata,
            string? provider,
            global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.AnthropicSafeguardResult, global::OpenRouter.ArmorSafeguardResult>>? safeguardResults,
            string? serviceTier,
            string? systemFingerprint,
            global::OpenRouter.BatchResultResponseBodyVariant1Usage? usage)
        {
            this.Alignment = alignment;
            this.Choices = choices ?? throw new global::System.ArgumentNullException(nameof(choices));
            this.Created = created;
            this.Debug = debug;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Object = @object;
            this.OpenrouterMetadata = openrouterMetadata;
            this.Provider = provider;
            this.SafeguardResults = safeguardResults;
            this.ServiceTier = serviceTier;
            this.SystemFingerprint = systemFingerprint;
            this.Usage = usage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchResultResponseBodyVariant1" /> class.
        /// </summary>
        public BatchResultResponseBodyVariant1()
        {
        }

    }
}