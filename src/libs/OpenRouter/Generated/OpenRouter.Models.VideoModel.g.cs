
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"allowed_passthrough_parameters":["personGeneration","aspectRatio","negativePrompt","conditioningScale","enhancePrompt"],"canonical_slug":"google/veo-3.1-20260320","created":1774277148,"creativity":null,"default_resolution":"720p","description":"Google video generation model","generate_audio":true,"hugging_face_id":null,"id":"google/veo-3.1","input_modalities":[{"type":"text"},{"supported_inputs":{"role":{"type":"enum","values":["first_frame","last_frame"]}},"type":"image"}],"name":"Google: Veo 3.1","output_modalities":[{"supported_parameters":{"aspect_ratio":{"type":"enum","values":["16:9","9:16"]},"duration":{"type":"enum","values":[4,6,8]},"generate_audio":{"type":"boolean"},"resolution":{"default":"720p","type":"enum","values":["720p","1080p","4K"]},"seed":{"type":"integer"},"size":{"type":"enum","values":["1280x720","1080x1920","1920x1080","720x1280","3840x2160","2160x3840"]}},"type":"video"}],"pricing_skus":{"duration_seconds_with_audio":"0.40","duration_seconds_with_audio_4k":"0.60","duration_seconds_without_audio":"0.20","duration_seconds_without_audio_4k":"0.40"},"required_input_modalities":["text"],"seed":true,"supported_aspect_ratios":["16:9","9:16"],"supported_durations":[4,6,8],"supported_frame_images":["first_frame","last_frame"],"supported_qualities":null,"supported_resolutions":["720p","1080p","4K"],"supported_sizes":["1280x720","1080x1920","1920x1080","720x1280","3840x2160","2160x3840"],"supported_tasks":null,"upscale_factor":null}
    /// </summary>
    public sealed partial class VideoModel
    {
        /// <summary>
        /// List of parameters that are allowed to be passed through to the provider
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_passthrough_parameters")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> AllowedPassthroughParameters { get; set; }

        /// <summary>
        /// Canonical slug for the model<br/>
        /// Example: openai/gpt-4
        /// </summary>
        /// <example>openai/gpt-4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("canonical_slug")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CanonicalSlug { get; set; }

        /// <summary>
        /// Unix timestamp of when the model was created<br/>
        /// Example: 1692901234
        /// </summary>
        /// <example>1692901234</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.UnixTimestampJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTimeOffset Created { get; set; }

        /// <summary>
        /// Supported creativity levels for video upscaling models
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creativity")]
        public global::System.Collections.Generic.IList<int>? Creativity { get; set; }

        /// <summary>
        /// Resolution the model renders and bills at when the request omits resolution. Omitted when the model does not publish one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_resolution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.VideoModelDefaultResolutionJsonConverter))]
        public global::OpenRouter.VideoModelDefaultResolution? DefaultResolution { get; set; }

        /// <summary>
        /// Description of the model<br/>
        /// Example: GPT-4 is a large multimodal model that can solve difficult problems with greater accuracy.
        /// </summary>
        /// <example>GPT-4 is a large multimodal model that can solve difficult problems with greater accuracy.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Whether the model generates audio alongside video by default (models with always-on audio report true here and omit generate_audio from output_modalities supported_parameters)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generate_audio")]
        public bool? GenerateAudio { get; set; }

        /// <summary>
        /// Hugging Face model identifier, if applicable<br/>
        /// Example: microsoft/DialoGPT-medium
        /// </summary>
        /// <example>microsoft/DialoGPT-medium</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("hugging_face_id")]
        public string? HuggingFaceId { get; set; }

        /// <summary>
        /// Unique identifier for the model<br/>
        /// Example: openai/gpt-4
        /// </summary>
        /// <example>openai/gpt-4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Typed inputs the model accepts, following the Models API V2 document. An image input lists the frame roles it may take and its limits. These describe the one endpoint this entry publishes, not every provider of the model. `references` counts image `input_references` only, not `frame_images`; `side_length`, `max_pixels` and `aspect_ratio` apply to both. The reference count is checked before a job is created. The other limits are checked then for the first 50 images, sent as data URLs or as links, but only for an image whose size is known at that point. Any other image goes to the provider unchecked and can still fail after submission. Examples are an image that cannot be downloaded or read, and a link on a request that uses your own provider key or a HIPAA-enabled account. A limit that is absent is not described, which does not mean there is none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_modalities")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2>? InputModalities { get; set; }

        /// <summary>
        /// Display name of the model<br/>
        /// Example: GPT-4
        /// </summary>
        /// <example>GPT-4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Typed outputs with the request fields each accepts, following the Models API V2 document. Pricing stays in `pricing_skus`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_modalities")]
        public global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2>? OutputModalities { get; set; }

        /// <summary>
        /// Pricing SKUs with provider prefix stripped, values as strings
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pricing_skus")]
        public global::System.Collections.Generic.Dictionary<string, string>? PricingSkus { get; set; }

        /// <summary>
        /// Baseline input modalities required for requests to the model (union of model-declared and adapter-enforced requirements). Empty when none are required. Some models allow a provider passthrough option to substitute for a required modality at request time (for example, HeyGen Avatar IV accepts an allowed provider.options.heygen.voice_id in place of an audio reference).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("required_input_modalities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.VideoModelRequiredInputModalitie> RequiredInputModalities { get; set; }

        /// <summary>
        /// Whether the model supports deterministic generation via seed parameter
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seed")]
        public bool? Seed { get; set; }

        /// <summary>
        /// Supported output aspect ratios
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_aspect_ratios")]
        public global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedAspectRatio>? SupportedAspectRatios { get; set; }

        /// <summary>
        /// Supported video durations in seconds. -1 means the model accepts duration -1 and chooses the length itself.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_durations")]
        public global::System.Collections.Generic.IList<int>? SupportedDurations { get; set; }

        /// <summary>
        /// Supported frame image types (e.g. first_frame, last_frame)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_frame_images")]
        public global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedFrameImage>? SupportedFrameImages { get; set; }

        /// <summary>
        /// Supported rendering quality tiers (e.g. low, high)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_qualities")]
        public global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedQualitie>? SupportedQualities { get; set; }

        /// <summary>
        /// Supported output resolutions
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_resolutions")]
        public global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedResolution>? SupportedResolutions { get; set; }

        /// <summary>
        /// Supported output sizes (width x height)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_sizes")]
        public global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedSize>? SupportedSizes { get; set; }

        /// <summary>
        /// Request task values the model accepts (generate, edit, extend). Null means generate only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_tasks")]
        public global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedTask>? SupportedTasks { get; set; }

        /// <summary>
        /// Supported upscale factor range for video upscaling models
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("upscale_factor")]
        public global::OpenRouter.VideoModelUpscaleFactor? UpscaleFactor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoModel" /> class.
        /// </summary>
        /// <param name="allowedPassthroughParameters">
        /// List of parameters that are allowed to be passed through to the provider
        /// </param>
        /// <param name="canonicalSlug">
        /// Canonical slug for the model<br/>
        /// Example: openai/gpt-4
        /// </param>
        /// <param name="created">
        /// Unix timestamp of when the model was created<br/>
        /// Example: 1692901234
        /// </param>
        /// <param name="id">
        /// Unique identifier for the model<br/>
        /// Example: openai/gpt-4
        /// </param>
        /// <param name="name">
        /// Display name of the model<br/>
        /// Example: GPT-4
        /// </param>
        /// <param name="requiredInputModalities">
        /// Baseline input modalities required for requests to the model (union of model-declared and adapter-enforced requirements). Empty when none are required. Some models allow a provider passthrough option to substitute for a required modality at request time (for example, HeyGen Avatar IV accepts an allowed provider.options.heygen.voice_id in place of an audio reference).
        /// </param>
        /// <param name="creativity">
        /// Supported creativity levels for video upscaling models
        /// </param>
        /// <param name="defaultResolution">
        /// Resolution the model renders and bills at when the request omits resolution. Omitted when the model does not publish one.
        /// </param>
        /// <param name="description">
        /// Description of the model<br/>
        /// Example: GPT-4 is a large multimodal model that can solve difficult problems with greater accuracy.
        /// </param>
        /// <param name="generateAudio">
        /// Whether the model generates audio alongside video by default (models with always-on audio report true here and omit generate_audio from output_modalities supported_parameters)
        /// </param>
        /// <param name="huggingFaceId">
        /// Hugging Face model identifier, if applicable<br/>
        /// Example: microsoft/DialoGPT-medium
        /// </param>
        /// <param name="inputModalities">
        /// Typed inputs the model accepts, following the Models API V2 document. An image input lists the frame roles it may take and its limits. These describe the one endpoint this entry publishes, not every provider of the model. `references` counts image `input_references` only, not `frame_images`; `side_length`, `max_pixels` and `aspect_ratio` apply to both. The reference count is checked before a job is created. The other limits are checked then for the first 50 images, sent as data URLs or as links, but only for an image whose size is known at that point. Any other image goes to the provider unchecked and can still fail after submission. Examples are an image that cannot be downloaded or read, and a link on a request that uses your own provider key or a HIPAA-enabled account. A limit that is absent is not described, which does not mean there is none.
        /// </param>
        /// <param name="outputModalities">
        /// Typed outputs with the request fields each accepts, following the Models API V2 document. Pricing stays in `pricing_skus`.
        /// </param>
        /// <param name="pricingSkus">
        /// Pricing SKUs with provider prefix stripped, values as strings
        /// </param>
        /// <param name="seed">
        /// Whether the model supports deterministic generation via seed parameter
        /// </param>
        /// <param name="supportedAspectRatios">
        /// Supported output aspect ratios
        /// </param>
        /// <param name="supportedDurations">
        /// Supported video durations in seconds. -1 means the model accepts duration -1 and chooses the length itself.
        /// </param>
        /// <param name="supportedFrameImages">
        /// Supported frame image types (e.g. first_frame, last_frame)
        /// </param>
        /// <param name="supportedQualities">
        /// Supported rendering quality tiers (e.g. low, high)
        /// </param>
        /// <param name="supportedResolutions">
        /// Supported output resolutions
        /// </param>
        /// <param name="supportedSizes">
        /// Supported output sizes (width x height)
        /// </param>
        /// <param name="supportedTasks">
        /// Request task values the model accepts (generate, edit, extend). Null means generate only.
        /// </param>
        /// <param name="upscaleFactor">
        /// Supported upscale factor range for video upscaling models
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoModel(
            global::System.Collections.Generic.IList<string> allowedPassthroughParameters,
            string canonicalSlug,
            global::System.DateTimeOffset created,
            string id,
            string name,
            global::System.Collections.Generic.IList<global::OpenRouter.VideoModelRequiredInputModalitie> requiredInputModalities,
            global::System.Collections.Generic.IList<int>? creativity,
            global::OpenRouter.VideoModelDefaultResolution? defaultResolution,
            string? description,
            bool? generateAudio,
            string? huggingFaceId,
            global::System.Collections.Generic.IList<global::OpenRouter.ModelInputModalityV2>? inputModalities,
            global::System.Collections.Generic.IList<global::OpenRouter.ModelOutputModalityV2>? outputModalities,
            global::System.Collections.Generic.Dictionary<string, string>? pricingSkus,
            bool? seed,
            global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedAspectRatio>? supportedAspectRatios,
            global::System.Collections.Generic.IList<int>? supportedDurations,
            global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedFrameImage>? supportedFrameImages,
            global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedQualitie>? supportedQualities,
            global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedResolution>? supportedResolutions,
            global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedSize>? supportedSizes,
            global::System.Collections.Generic.IList<global::OpenRouter.VideoModelSupportedTask>? supportedTasks,
            global::OpenRouter.VideoModelUpscaleFactor? upscaleFactor)
        {
            this.AllowedPassthroughParameters = allowedPassthroughParameters ?? throw new global::System.ArgumentNullException(nameof(allowedPassthroughParameters));
            this.CanonicalSlug = canonicalSlug ?? throw new global::System.ArgumentNullException(nameof(canonicalSlug));
            this.Created = created;
            this.Creativity = creativity;
            this.DefaultResolution = defaultResolution;
            this.Description = description;
            this.GenerateAudio = generateAudio;
            this.HuggingFaceId = huggingFaceId;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.InputModalities = inputModalities;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.OutputModalities = outputModalities;
            this.PricingSkus = pricingSkus;
            this.RequiredInputModalities = requiredInputModalities ?? throw new global::System.ArgumentNullException(nameof(requiredInputModalities));
            this.Seed = seed;
            this.SupportedAspectRatios = supportedAspectRatios;
            this.SupportedDurations = supportedDurations;
            this.SupportedFrameImages = supportedFrameImages;
            this.SupportedQualities = supportedQualities;
            this.SupportedResolutions = supportedResolutions;
            this.SupportedSizes = supportedSizes;
            this.SupportedTasks = supportedTasks;
            this.UpscaleFactor = upscaleFactor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoModel" /> class.
        /// </summary>
        public VideoModel()
        {
        }

    }
}