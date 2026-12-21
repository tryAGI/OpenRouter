
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Provider-specific options keyed by provider slug. The provider segment is case-insensitive; an endpoint tag after `/` must match the endpoint slug exactly. Only options for the matched provider are forwarded; the rest are ignored. Unrecognized keys are silently dropped.<br/>
    /// Example: {"openai":{"max_tokens":1000}}
    /// </summary>
    public sealed partial class ProviderOptions
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("01ai")]
        public object? x01ai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai21")]
        public object? Ai21 { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aion-labs")]
        public object? AionLabs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("akashml")]
        public object? Akashml { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alchemy")]
        public object? Alchemy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alibaba")]
        public object? Alibaba { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amazon-bedrock")]
        public object? AmazonBedrock { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amazon-bedrock/claude-on-aws")]
        public object? AmazonBedrockClaudeOnAws { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amazon-nova")]
        public object? AmazonNova { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ambient")]
        public object? Ambient { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("antdigital")]
        public object? Antdigital { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("anthropic")]
        public object? Anthropic { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("anthropic/2")]
        public object? Anthropic2 { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("anyscale")]
        public object? Anyscale { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arcee-ai")]
        public object? ArceeAi { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assemblyai")]
        public object? Assemblyai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("atlas-cloud")]
        public object? AtlasCloud { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("atoma")]
        public object? Atoma { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avian")]
        public object? Avian { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("azure")]
        public object? Azure { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("baidu")]
        public object? Baidu { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("baseten")]
        public object? Baseten { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("black-forest-labs")]
        public object? BlackForestLabs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byteplus")]
        public object? Byteplus { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("celeris")]
        public object? Celeris { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("centml")]
        public object? Centml { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cerebras")]
        public object? Cerebras { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chutes")]
        public object? Chutes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cirrascale")]
        public object? Cirrascale { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clarifai")]
        public object? Clarifai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claude-on-aws")]
        public object? ClaudeOnAws { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cloudflare")]
        public object? Cloudflare { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cohere")]
        public object? Cohere { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidential-ai")]
        public object? ConfidentialAi { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("coreweave")]
        public object? Coreweave { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cosine")]
        public object? Cosine { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("crofai")]
        public object? Crofai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("crucible")]
        public object? Crucible { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("crusoe")]
        public object? Crusoe { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("darkbloom")]
        public object? Darkbloom { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("databricks")]
        public object? Databricks { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decart")]
        public object? Decart { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deepgram")]
        public object? Deepgram { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deepinfra")]
        public object? Deepinfra { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deepseek")]
        public object? Deepseek { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dekallm")]
        public object? Dekallm { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("digitalocean")]
        public object? Digitalocean { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("doubleword")]
        public object? Doubleword { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("elevenlabs")]
        public object? Elevenlabs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enfer")]
        public object? Enfer { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fake-provider")]
        public object? FakeProvider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fal")]
        public object? Fal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("featherless")]
        public object? Featherless { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fireworks")]
        public object? Fireworks { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fish-audio")]
        public object? FishAudio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("friendli")]
        public object? Friendli { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gmicloud")]
        public object? Gmicloud { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("google-ai-studio")]
        public object? GoogleAiStudio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("google-vertex")]
        public object? GoogleVertex { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gopomelo")]
        public object? Gopomelo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groq")]
        public object? Groq { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("heygen")]
        public object? Heygen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("huggingface")]
        public object? Huggingface { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hyperbolic")]
        public object? Hyperbolic { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hyperbolic-quantized")]
        public object? HyperbolicQuantized { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inception")]
        public object? Inception { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inceptron")]
        public object? Inceptron { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inferact-vllm")]
        public object? InferactVllm { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inference-net")]
        public object? InferenceNet { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("infermatic")]
        public object? Infermatic { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inflection")]
        public object? Inflection { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inocloud")]
        public object? Inocloud { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inworld")]
        public object? Inworld { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("io-net")]
        public object? IoNet { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ionstream")]
        public object? Ionstream { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("juice")]
        public object? Juice { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("klusterai")]
        public object? Klusterai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("krea")]
        public object? Krea { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kt")]
        public object? Kt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lambda")]
        public object? Lambda { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langchain")]
        public object? Langchain { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lepton")]
        public object? Lepton { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("liquid")]
        public object? Liquid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lynn")]
        public object? Lynn { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lynn-private")]
        public object? LynnPrivate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("makora")]
        public object? Makora { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mancer")]
        public object? Mancer { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mancer-old")]
        public object? MancerOld { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mara")]
        public object? Mara { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("meta")]
        public object? Meta { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("minimax")]
        public object? Minimax { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mistral")]
        public object? Mistral { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modal")]
        public object? Modal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelrun")]
        public object? Modelrun { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modular")]
        public object? Modular { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("moonshotai")]
        public object? Moonshotai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("morph")]
        public object? Morph { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ncompass")]
        public object? Ncompass { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("near-ai")]
        public object? NearAi { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nebius")]
        public object? Nebius { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nex-agi")]
        public object? NexAgi { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextbit")]
        public object? Nextbit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nineteen")]
        public object? Nineteen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("novita")]
        public object? Novita { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nscale")]
        public object? Nscale { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nvidia")]
        public object? Nvidia { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("octoai")]
        public object? Octoai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ollama")]
        public object? Ollama { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("open-inference")]
        public object? OpenInference { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("openai")]
        public object? Openai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ornn")]
        public object? Ornn { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parallel")]
        public object? Parallel { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parasail")]
        public object? Parasail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pareto-alpha")]
        public object? ParetoAlpha { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pareto-inference")]
        public object? ParetoInference { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("particle-ai")]
        public object? ParticleAi { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pearl-research")]
        public object? PearlResearch { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("perceptron")]
        public object? Perceptron { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("perplexity")]
        public object? Perplexity { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phala")]
        public object? Phala { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("poolside")]
        public object? Poolside { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("primalabs")]
        public object? Primalabs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("primeintellect")]
        public object? Primeintellect { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quiver")]
        public object? Quiver { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recraft")]
        public object? Recraft { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recursal")]
        public object? Recursal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recursive")]
        public object? Recursive { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reflection")]
        public object? Reflection { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reka")]
        public object? Reka { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("relace")]
        public object? Relace { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("replicate")]
        public object? Replicate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("respan")]
        public object? Respan { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("river")]
        public object? River { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runway")]
        public object? Runway { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sail-research")]
        public object? SailResearch { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sakana")]
        public object? Sakana { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sakana-ai")]
        public object? SakanaAi { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sambanova")]
        public object? Sambanova { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sambanova-cloaked")]
        public object? SambanovaCloaked { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scaledown")]
        public object? Scaledown { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seed")]
        public object? Seed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sf-compute")]
        public object? SfCompute { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("siliconflow")]
        public object? Siliconflow { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceful")]
        public object? Sourceful { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speechify")]
        public object? Speechify { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stealth")]
        public object? Stealth { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stepfun")]
        public object? Stepfun { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("streamlake")]
        public object? Streamlake { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subquadratic")]
        public object? Subquadratic { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("switchpoint")]
        public object? Switchpoint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targon")]
        public object? Targon { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tencent")]
        public object? Tencent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenstorrent")]
        public object? Tenstorrent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thinkingmachines")]
        public object? Thinkingmachines { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tinfoil")]
        public object? Tinfoil { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("together")]
        public object? Together { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("together-lite")]
        public object? TogetherLite { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("typesafe")]
        public object? Typesafe { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ubicloud")]
        public object? Ubicloud { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unbiased")]
        public object? Unbiased { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("upstage")]
        public object? Upstage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("venice")]
        public object? Venice { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voyageai")]
        public object? Voyageai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wafer")]
        public object? Wafer { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wandb")]
        public object? Wandb { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wandb-legacy")]
        public object? WandbLegacy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("xai")]
        public object? Xai { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("xiaomi")]
        public object? Xiaomi { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("z-ai")]
        public object? ZAi { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderOptions" /> class.
        /// </summary>
        /// <param name="x01ai"></param>
        /// <param name="ai21"></param>
        /// <param name="aionLabs"></param>
        /// <param name="akashml"></param>
        /// <param name="alchemy"></param>
        /// <param name="alibaba"></param>
        /// <param name="amazonBedrock"></param>
        /// <param name="amazonBedrockClaudeOnAws"></param>
        /// <param name="amazonNova"></param>
        /// <param name="ambient"></param>
        /// <param name="antdigital"></param>
        /// <param name="anthropic"></param>
        /// <param name="anthropic2"></param>
        /// <param name="anyscale"></param>
        /// <param name="arceeAi"></param>
        /// <param name="assemblyai"></param>
        /// <param name="atlasCloud"></param>
        /// <param name="atoma"></param>
        /// <param name="avian"></param>
        /// <param name="azure"></param>
        /// <param name="baidu"></param>
        /// <param name="baseten"></param>
        /// <param name="blackForestLabs"></param>
        /// <param name="byteplus"></param>
        /// <param name="celeris"></param>
        /// <param name="centml"></param>
        /// <param name="cerebras"></param>
        /// <param name="chutes"></param>
        /// <param name="cirrascale"></param>
        /// <param name="clarifai"></param>
        /// <param name="claudeOnAws"></param>
        /// <param name="cloudflare"></param>
        /// <param name="cohere"></param>
        /// <param name="confidentialAi"></param>
        /// <param name="coreweave"></param>
        /// <param name="cosine"></param>
        /// <param name="crofai"></param>
        /// <param name="crucible"></param>
        /// <param name="crusoe"></param>
        /// <param name="darkbloom"></param>
        /// <param name="databricks"></param>
        /// <param name="decart"></param>
        /// <param name="deepgram"></param>
        /// <param name="deepinfra"></param>
        /// <param name="deepseek"></param>
        /// <param name="dekallm"></param>
        /// <param name="digitalocean"></param>
        /// <param name="doubleword"></param>
        /// <param name="elevenlabs"></param>
        /// <param name="enfer"></param>
        /// <param name="fakeProvider"></param>
        /// <param name="fal"></param>
        /// <param name="featherless"></param>
        /// <param name="fireworks"></param>
        /// <param name="fishAudio"></param>
        /// <param name="friendli"></param>
        /// <param name="gmicloud"></param>
        /// <param name="googleAiStudio"></param>
        /// <param name="googleVertex"></param>
        /// <param name="gopomelo"></param>
        /// <param name="groq"></param>
        /// <param name="heygen"></param>
        /// <param name="huggingface"></param>
        /// <param name="hyperbolic"></param>
        /// <param name="hyperbolicQuantized"></param>
        /// <param name="inception"></param>
        /// <param name="inceptron"></param>
        /// <param name="inferactVllm"></param>
        /// <param name="inferenceNet"></param>
        /// <param name="infermatic"></param>
        /// <param name="inflection"></param>
        /// <param name="inocloud"></param>
        /// <param name="inworld"></param>
        /// <param name="ioNet"></param>
        /// <param name="ionstream"></param>
        /// <param name="juice"></param>
        /// <param name="klusterai"></param>
        /// <param name="krea"></param>
        /// <param name="kt"></param>
        /// <param name="lambda"></param>
        /// <param name="langchain"></param>
        /// <param name="lepton"></param>
        /// <param name="liquid"></param>
        /// <param name="lynn"></param>
        /// <param name="lynnPrivate"></param>
        /// <param name="makora"></param>
        /// <param name="mancer"></param>
        /// <param name="mancerOld"></param>
        /// <param name="mara"></param>
        /// <param name="meta"></param>
        /// <param name="minimax"></param>
        /// <param name="mistral"></param>
        /// <param name="modal"></param>
        /// <param name="modelrun"></param>
        /// <param name="modular"></param>
        /// <param name="moonshotai"></param>
        /// <param name="morph"></param>
        /// <param name="ncompass"></param>
        /// <param name="nearAi"></param>
        /// <param name="nebius"></param>
        /// <param name="nexAgi"></param>
        /// <param name="nextbit"></param>
        /// <param name="nineteen"></param>
        /// <param name="novita"></param>
        /// <param name="nscale"></param>
        /// <param name="nvidia"></param>
        /// <param name="octoai"></param>
        /// <param name="ollama"></param>
        /// <param name="openInference"></param>
        /// <param name="openai"></param>
        /// <param name="ornn"></param>
        /// <param name="parallel"></param>
        /// <param name="parasail"></param>
        /// <param name="paretoAlpha"></param>
        /// <param name="paretoInference"></param>
        /// <param name="particleAi"></param>
        /// <param name="pearlResearch"></param>
        /// <param name="perceptron"></param>
        /// <param name="perplexity"></param>
        /// <param name="phala"></param>
        /// <param name="poolside"></param>
        /// <param name="primalabs"></param>
        /// <param name="primeintellect"></param>
        /// <param name="quiver"></param>
        /// <param name="recraft"></param>
        /// <param name="recursal"></param>
        /// <param name="recursive"></param>
        /// <param name="reflection"></param>
        /// <param name="reka"></param>
        /// <param name="relace"></param>
        /// <param name="replicate"></param>
        /// <param name="respan"></param>
        /// <param name="river"></param>
        /// <param name="runway"></param>
        /// <param name="sailResearch"></param>
        /// <param name="sakana"></param>
        /// <param name="sakanaAi"></param>
        /// <param name="sambanova"></param>
        /// <param name="sambanovaCloaked"></param>
        /// <param name="scaledown"></param>
        /// <param name="seed"></param>
        /// <param name="sfCompute"></param>
        /// <param name="siliconflow"></param>
        /// <param name="sourceful"></param>
        /// <param name="speechify"></param>
        /// <param name="stealth"></param>
        /// <param name="stepfun"></param>
        /// <param name="streamlake"></param>
        /// <param name="subquadratic"></param>
        /// <param name="switchpoint"></param>
        /// <param name="targon"></param>
        /// <param name="tencent"></param>
        /// <param name="tenstorrent"></param>
        /// <param name="thinkingmachines"></param>
        /// <param name="tinfoil"></param>
        /// <param name="together"></param>
        /// <param name="togetherLite"></param>
        /// <param name="typesafe"></param>
        /// <param name="ubicloud"></param>
        /// <param name="unbiased"></param>
        /// <param name="upstage"></param>
        /// <param name="venice"></param>
        /// <param name="voyageai"></param>
        /// <param name="wafer"></param>
        /// <param name="wandb"></param>
        /// <param name="wandbLegacy"></param>
        /// <param name="xai"></param>
        /// <param name="xiaomi"></param>
        /// <param name="zAi"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderOptions(
            object? x01ai,
            object? ai21,
            object? aionLabs,
            object? akashml,
            object? alchemy,
            object? alibaba,
            object? amazonBedrock,
            object? amazonBedrockClaudeOnAws,
            object? amazonNova,
            object? ambient,
            object? antdigital,
            object? anthropic,
            object? anthropic2,
            object? anyscale,
            object? arceeAi,
            object? assemblyai,
            object? atlasCloud,
            object? atoma,
            object? avian,
            object? azure,
            object? baidu,
            object? baseten,
            object? blackForestLabs,
            object? byteplus,
            object? celeris,
            object? centml,
            object? cerebras,
            object? chutes,
            object? cirrascale,
            object? clarifai,
            object? claudeOnAws,
            object? cloudflare,
            object? cohere,
            object? confidentialAi,
            object? coreweave,
            object? cosine,
            object? crofai,
            object? crucible,
            object? crusoe,
            object? darkbloom,
            object? databricks,
            object? decart,
            object? deepgram,
            object? deepinfra,
            object? deepseek,
            object? dekallm,
            object? digitalocean,
            object? doubleword,
            object? elevenlabs,
            object? enfer,
            object? fakeProvider,
            object? fal,
            object? featherless,
            object? fireworks,
            object? fishAudio,
            object? friendli,
            object? gmicloud,
            object? googleAiStudio,
            object? googleVertex,
            object? gopomelo,
            object? groq,
            object? heygen,
            object? huggingface,
            object? hyperbolic,
            object? hyperbolicQuantized,
            object? inception,
            object? inceptron,
            object? inferactVllm,
            object? inferenceNet,
            object? infermatic,
            object? inflection,
            object? inocloud,
            object? inworld,
            object? ioNet,
            object? ionstream,
            object? juice,
            object? klusterai,
            object? krea,
            object? kt,
            object? lambda,
            object? langchain,
            object? lepton,
            object? liquid,
            object? lynn,
            object? lynnPrivate,
            object? makora,
            object? mancer,
            object? mancerOld,
            object? mara,
            object? meta,
            object? minimax,
            object? mistral,
            object? modal,
            object? modelrun,
            object? modular,
            object? moonshotai,
            object? morph,
            object? ncompass,
            object? nearAi,
            object? nebius,
            object? nexAgi,
            object? nextbit,
            object? nineteen,
            object? novita,
            object? nscale,
            object? nvidia,
            object? octoai,
            object? ollama,
            object? openInference,
            object? openai,
            object? ornn,
            object? parallel,
            object? parasail,
            object? paretoAlpha,
            object? paretoInference,
            object? particleAi,
            object? pearlResearch,
            object? perceptron,
            object? perplexity,
            object? phala,
            object? poolside,
            object? primalabs,
            object? primeintellect,
            object? quiver,
            object? recraft,
            object? recursal,
            object? recursive,
            object? reflection,
            object? reka,
            object? relace,
            object? replicate,
            object? respan,
            object? river,
            object? runway,
            object? sailResearch,
            object? sakana,
            object? sakanaAi,
            object? sambanova,
            object? sambanovaCloaked,
            object? scaledown,
            object? seed,
            object? sfCompute,
            object? siliconflow,
            object? sourceful,
            object? speechify,
            object? stealth,
            object? stepfun,
            object? streamlake,
            object? subquadratic,
            object? switchpoint,
            object? targon,
            object? tencent,
            object? tenstorrent,
            object? thinkingmachines,
            object? tinfoil,
            object? together,
            object? togetherLite,
            object? typesafe,
            object? ubicloud,
            object? unbiased,
            object? upstage,
            object? venice,
            object? voyageai,
            object? wafer,
            object? wandb,
            object? wandbLegacy,
            object? xai,
            object? xiaomi,
            object? zAi)
        {
            this.x01ai = x01ai;
            this.Ai21 = ai21;
            this.AionLabs = aionLabs;
            this.Akashml = akashml;
            this.Alchemy = alchemy;
            this.Alibaba = alibaba;
            this.AmazonBedrock = amazonBedrock;
            this.AmazonBedrockClaudeOnAws = amazonBedrockClaudeOnAws;
            this.AmazonNova = amazonNova;
            this.Ambient = ambient;
            this.Antdigital = antdigital;
            this.Anthropic = anthropic;
            this.Anthropic2 = anthropic2;
            this.Anyscale = anyscale;
            this.ArceeAi = arceeAi;
            this.Assemblyai = assemblyai;
            this.AtlasCloud = atlasCloud;
            this.Atoma = atoma;
            this.Avian = avian;
            this.Azure = azure;
            this.Baidu = baidu;
            this.Baseten = baseten;
            this.BlackForestLabs = blackForestLabs;
            this.Byteplus = byteplus;
            this.Celeris = celeris;
            this.Centml = centml;
            this.Cerebras = cerebras;
            this.Chutes = chutes;
            this.Cirrascale = cirrascale;
            this.Clarifai = clarifai;
            this.ClaudeOnAws = claudeOnAws;
            this.Cloudflare = cloudflare;
            this.Cohere = cohere;
            this.ConfidentialAi = confidentialAi;
            this.Coreweave = coreweave;
            this.Cosine = cosine;
            this.Crofai = crofai;
            this.Crucible = crucible;
            this.Crusoe = crusoe;
            this.Darkbloom = darkbloom;
            this.Databricks = databricks;
            this.Decart = decart;
            this.Deepgram = deepgram;
            this.Deepinfra = deepinfra;
            this.Deepseek = deepseek;
            this.Dekallm = dekallm;
            this.Digitalocean = digitalocean;
            this.Doubleword = doubleword;
            this.Elevenlabs = elevenlabs;
            this.Enfer = enfer;
            this.FakeProvider = fakeProvider;
            this.Fal = fal;
            this.Featherless = featherless;
            this.Fireworks = fireworks;
            this.FishAudio = fishAudio;
            this.Friendli = friendli;
            this.Gmicloud = gmicloud;
            this.GoogleAiStudio = googleAiStudio;
            this.GoogleVertex = googleVertex;
            this.Gopomelo = gopomelo;
            this.Groq = groq;
            this.Heygen = heygen;
            this.Huggingface = huggingface;
            this.Hyperbolic = hyperbolic;
            this.HyperbolicQuantized = hyperbolicQuantized;
            this.Inception = inception;
            this.Inceptron = inceptron;
            this.InferactVllm = inferactVllm;
            this.InferenceNet = inferenceNet;
            this.Infermatic = infermatic;
            this.Inflection = inflection;
            this.Inocloud = inocloud;
            this.Inworld = inworld;
            this.IoNet = ioNet;
            this.Ionstream = ionstream;
            this.Juice = juice;
            this.Klusterai = klusterai;
            this.Krea = krea;
            this.Kt = kt;
            this.Lambda = lambda;
            this.Langchain = langchain;
            this.Lepton = lepton;
            this.Liquid = liquid;
            this.Lynn = lynn;
            this.LynnPrivate = lynnPrivate;
            this.Makora = makora;
            this.Mancer = mancer;
            this.MancerOld = mancerOld;
            this.Mara = mara;
            this.Meta = meta;
            this.Minimax = minimax;
            this.Mistral = mistral;
            this.Modal = modal;
            this.Modelrun = modelrun;
            this.Modular = modular;
            this.Moonshotai = moonshotai;
            this.Morph = morph;
            this.Ncompass = ncompass;
            this.NearAi = nearAi;
            this.Nebius = nebius;
            this.NexAgi = nexAgi;
            this.Nextbit = nextbit;
            this.Nineteen = nineteen;
            this.Novita = novita;
            this.Nscale = nscale;
            this.Nvidia = nvidia;
            this.Octoai = octoai;
            this.Ollama = ollama;
            this.OpenInference = openInference;
            this.Openai = openai;
            this.Ornn = ornn;
            this.Parallel = parallel;
            this.Parasail = parasail;
            this.ParetoAlpha = paretoAlpha;
            this.ParetoInference = paretoInference;
            this.ParticleAi = particleAi;
            this.PearlResearch = pearlResearch;
            this.Perceptron = perceptron;
            this.Perplexity = perplexity;
            this.Phala = phala;
            this.Poolside = poolside;
            this.Primalabs = primalabs;
            this.Primeintellect = primeintellect;
            this.Quiver = quiver;
            this.Recraft = recraft;
            this.Recursal = recursal;
            this.Recursive = recursive;
            this.Reflection = reflection;
            this.Reka = reka;
            this.Relace = relace;
            this.Replicate = replicate;
            this.Respan = respan;
            this.River = river;
            this.Runway = runway;
            this.SailResearch = sailResearch;
            this.Sakana = sakana;
            this.SakanaAi = sakanaAi;
            this.Sambanova = sambanova;
            this.SambanovaCloaked = sambanovaCloaked;
            this.Scaledown = scaledown;
            this.Seed = seed;
            this.SfCompute = sfCompute;
            this.Siliconflow = siliconflow;
            this.Sourceful = sourceful;
            this.Speechify = speechify;
            this.Stealth = stealth;
            this.Stepfun = stepfun;
            this.Streamlake = streamlake;
            this.Subquadratic = subquadratic;
            this.Switchpoint = switchpoint;
            this.Targon = targon;
            this.Tencent = tencent;
            this.Tenstorrent = tenstorrent;
            this.Thinkingmachines = thinkingmachines;
            this.Tinfoil = tinfoil;
            this.Together = together;
            this.TogetherLite = togetherLite;
            this.Typesafe = typesafe;
            this.Ubicloud = ubicloud;
            this.Unbiased = unbiased;
            this.Upstage = upstage;
            this.Venice = venice;
            this.Voyageai = voyageai;
            this.Wafer = wafer;
            this.Wandb = wandb;
            this.WandbLegacy = wandbLegacy;
            this.Xai = xai;
            this.Xiaomi = xiaomi;
            this.ZAi = zAi;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderOptions" /> class.
        /// </summary>
        public ProviderOptions()
        {
        }

    }
}