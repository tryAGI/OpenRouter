#nullable enable

namespace OpenRouter
{
    public partial interface IImagesClient
    {
        /// <summary>
        /// Create an image generation job<br/>
        /// Submits an asynchronous image generation job and returns `202` with a job (`ImageGenerationJobResponse`) as soon as it is accepted. Poll `GET /images/jobs/{jobId}` (the returned `polling_url`) until `status` is `completed` or `failed`. Outputs are always delivered as signed download URLs (`response_format` is treated as `url`), so the request is rejected with a 400 when URLs cannot be issued for the caller: `stream: true`, zero data retention (`provider.zdr`, or any zero-data-retention setting on the account or its guardrails, even one the synchronous request would not apply), stored URLs not being available for the account, or layer decomposition, whose layer metadata a job does not return. A job fails if the outputs cannot be stored. At 15 minutes, cancellation is initiated and callers should keep polling until `status` is `completed` or `failed` (a run that already delivered while settling can still complete). Completed results stay readable until the earlier of 24 hours or `expires_at` (signed URL expiry); failed jobs stay readable for 24 hours. An identical retry within 24 hours of acceptance returns the original 202 receipt, not current job status. An in-progress submission returns 409 for up to 15 minutes; an unresolved outcome then returns 503 for the rest of the claim window (24 hours from the pending deadline). Reusing a key with a different valid request returns 422.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ImageGenerationJobResponse> CreateJobAsync(

            global::OpenRouter.ImageGenerationRequest request,
            string? idempotencyKey = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an image generation job<br/>
        /// Submits an asynchronous image generation job and returns `202` with a job (`ImageGenerationJobResponse`) as soon as it is accepted. Poll `GET /images/jobs/{jobId}` (the returned `polling_url`) until `status` is `completed` or `failed`. Outputs are always delivered as signed download URLs (`response_format` is treated as `url`), so the request is rejected with a 400 when URLs cannot be issued for the caller: `stream: true`, zero data retention (`provider.zdr`, or any zero-data-retention setting on the account or its guardrails, even one the synchronous request would not apply), stored URLs not being available for the account, or layer decomposition, whose layer metadata a job does not return. A job fails if the outputs cannot be stored. At 15 minutes, cancellation is initiated and callers should keep polling until `status` is `completed` or `failed` (a run that already delivered while settling can still complete). Completed results stay readable until the earlier of 24 hours or `expires_at` (signed URL expiry); failed jobs stay readable for 24 hours. An identical retry within 24 hours of acceptance returns the original 202 receipt, not current job status. An in-progress submission returns 409 for up to 15 minutes; an unresolved outcome then returns 503 for the rest of the claim window (24 hours from the pending deadline). Reusing a key with a different valid request returns 422.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.ImageGenerationJobResponse>> CreateJobAsResponseAsync(

            global::OpenRouter.ImageGenerationRequest request,
            string? idempotencyKey = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an image generation job<br/>
        /// Submits an asynchronous image generation job and returns `202` with a job (`ImageGenerationJobResponse`) as soon as it is accepted. Poll `GET /images/jobs/{jobId}` (the returned `polling_url`) until `status` is `completed` or `failed`. Outputs are always delivered as signed download URLs (`response_format` is treated as `url`), so the request is rejected with a 400 when URLs cannot be issued for the caller: `stream: true`, zero data retention (`provider.zdr`, or any zero-data-retention setting on the account or its guardrails, even one the synchronous request would not apply), stored URLs not being available for the account, or layer decomposition, whose layer metadata a job does not return. A job fails if the outputs cannot be stored. At 15 minutes, cancellation is initiated and callers should keep polling until `status` is `completed` or `failed` (a run that already delivered while settling can still complete). Completed results stay readable until the earlier of 24 hours or `expires_at` (signed URL expiry); failed jobs stay readable for 24 hours. An identical retry within 24 hours of acceptance returns the original 202 receipt, not current job status. An in-progress submission returns 409 for up to 15 minutes; an unresolved outcome then returns 503 for the rest of the claim window (24 hours from the pending deadline). Reusing a key with a different valid request returns 422.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="aspectRatio">
        /// Normalized aspect ratio of the generated image. Providers clamp to their supported subset.<br/>
        /// Example: 16:9
        /// </param>
        /// <param name="background">
        /// Background treatment. `transparent` requires an output_format that supports alpha (png or webp).<br/>
        /// Example: auto
        /// </param>
        /// <param name="frameCount">
        /// Number of animation frames (2-64) when `output_format` is `gif`. Only honored by models that produce animations; each accepts its own range and rejects values outside it. Ignored otherwise.<br/>
        /// Example: 8
        /// </param>
        /// <param name="frameDurationMs">
        /// Display time of each animation frame in milliseconds (20-2000) when `output_format` is `gif`. Ignored by models that do not produce animations.<br/>
        /// Example: 100
        /// </param>
        /// <param name="imageEditDetails">
        /// Provider edit state from a previous image response (`data[].image_edit_details`), passed back unchanged together with that image in `input_references` to continue editing it. Forwarded only to the provider named by its `format` (OpenAI gpt-image `encrypted_edit_state`, Gemini `thoughtSignature`) and ignored by other providers. For Gemini, put that image first in `input_references`.
        /// </param>
        /// <param name="inputReferences">
        /// Reference images to guide image-to-image generation, as base64 data URLs or HTTP(S) URLs.
        /// </param>
        /// <param name="markup">
        /// A transparent PNG overlay (arrows, circles, annotations) with the same dimensions as the first reference image, as a base64 data URL or HTTP(S) URL, guiding where an edit applies. Image-to-image requests only; honored by models with markup-guided editing (OpenAI gpt-image-2.6) and ignored otherwise.<br/>
        /// Example: {"image_url":{"url":"https://example.com/image.png"},"type":"image_url"}
        /// </param>
        /// <param name="model">
        /// The image generation model to use<br/>
        /// Example: bytedance-seed/seedream-4.5
        /// </param>
        /// <param name="n">
        /// Upper bound on the number of images to generate (1-10). Providers may return fewer images, and providers that only support single-image generation reject n &gt; 1.<br/>
        /// Example: 1
        /// </param>
        /// <param name="outputCompression">
        /// Compression level (0-100) for jpeg/webp output. Ignored by providers without a compression knob; providers that honor it may reject it with other output formats (e.g. OpenAI requires output_format "jpeg" or "webp").<br/>
        /// Example: 100
        /// </param>
        /// <param name="outputFormat">
        /// Encoding of the returned image bytes. Most models produce raster formats (png, jpeg, webp). SVG is supported by vectorization models (e.g. Quiver) — the SVG markup is UTF-8 base64-encoded in `b64_json`. GIF produces an animation on models that support it (OpenAI gpt-image-2.6; see `frame_count`).<br/>
        /// Example: png
        /// </param>
        /// <param name="prompt">
        /// Text description of the desired image. Required by every model except image-only tools such as background removal, which reject requests without an input image instead.<br/>
        /// Example: a red panda astronaut floating in space, studio lighting
        /// </param>
        /// <param name="provider">
        /// Provider routing preferences and provider-specific passthrough configuration.<br/>
        /// Example: {"allow_fallbacks":false,"only":["google-ai-studio"]}
        /// </param>
        /// <param name="quality">
        /// Rendering quality. Providers without a quality knob ignore this.<br/>
        /// Example: high
        /// </param>
        /// <param name="resolution">
        /// Normalized resolution tier of the generated image. Concrete pixel dimensions are derived per-provider.<br/>
        /// Example: 2K
        /// </param>
        /// <param name="responseFormat">
        /// `b64_json` (default) returns the image bytes inline. `url` stores each output in OpenRouter storage and returns a signed download URL in place of the bytes. The URL is a bearer link: anyone holding it can download the image until it expires, up to 24 hours after the image was stored (use `expires_at`); the stored copy is deleted by the storage lifecycle within the following day. The response falls back to `b64_json` when a URL cannot be issued: streaming responses, zero-data-retention requests (account settings, guardrails or `provider.zdr`) or endpoints, or storage being unavailable.<br/>
        /// Example: url
        /// </param>
        /// <param name="seed">
        /// If specified, the generation will sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed for all providers.
        /// </param>
        /// <param name="sessionId">
        /// A unique identifier for grouping related requests (e.g., a conversation or agent workflow). Used for observability grouping in Broadcast and private logging; never sent to the provider. If provided in both the request body and the x-session-id header, the body value takes precedence. Maximum of 256 characters.<br/>
        /// Example: session-1234
        /// </param>
        /// <param name="size">
        /// Optional. A convenience shorthand for output dimensions — pass a tier ("2K", "4K") or explicit pixels ("2048x2048"). A tier size is equivalent to setting `resolution` and combines with `aspect_ratio`. Explicit pixel sizes are provider-dependent: providers that accept them treat the value as authoritative and reject a mismatched `resolution` or `aspect_ratio` alongside it with a 400. xAI and Sourceful V2/V2.5 reject explicit pixel sizes (use `resolution` and `aspect_ratio` there); Sourceful V2.6 supports them within its dimension limits and does not allow combining them with `resolution` or `aspect_ratio`.<br/>
        /// Example: 2K
        /// </param>
        /// <param name="stream">
        /// If true, returns Server-Sent Events (SSE) on endpoints with `supports_streaming: true`. OpenRouter requests up to 2 partial images automatically on OpenAI streams (`partial_images` is not a separate request parameter), though whether intermediate `image_generation.partial_image` events arrive depends on the upstream model—OpenAI `gpt-image-2*` models emit only the final `image_generation.completed` event with no intermediate partial images. OpenRouter sends SSE comment keepalives while the image renders. Non-streaming endpoints ignore this flag and return a buffered response.
        /// </param>
        /// <param name="trace">
        /// Metadata for observability and tracing. Known keys (trace_id, trace_name, span_name, generation_name, parent_span_id) have special handling. Additional keys are passed through as custom metadata to configured broadcast destinations.<br/>
        /// Example: {"trace_id":"trace-abc123","trace_name":"my-app-trace"}
        /// </param>
        /// <param name="user">
        /// A stable identifier for your end-users. Used to help detect and prevent abuse. Never sent to providers verbatim: for providers whose data policy requires user IDs, it is folded into a hashed, per-account upstream user identifier.<br/>
        /// Example: end-user-abc123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.ImageGenerationJobResponse> CreateJobAsync(
            string model,
            string? idempotencyKey = default,
            global::OpenRouter.ImageGenerationRequestAspectRatio? aspectRatio = default,
            global::OpenRouter.ImageGenerationRequestBackground? background = default,
            int? frameCount = default,
            int? frameDurationMs = default,
            global::System.Collections.Generic.IList<global::OpenRouter.ImageEditDetail>? imageEditDetails = default,
            global::System.Collections.Generic.IList<global::OpenRouter.ContentPartImage>? inputReferences = default,
            global::OpenRouter.AllOf<global::OpenRouter.ContentPartImage, object>? markup = default,
            int? n = default,
            int? outputCompression = default,
            global::OpenRouter.ImageGenerationRequestOutputFormat? outputFormat = default,
            string? prompt = default,
            global::OpenRouter.ImageGenerationProviderPreferences? provider = default,
            global::OpenRouter.ImageGenerationRequestQuality? quality = default,
            global::OpenRouter.ImageGenerationRequestResolution? resolution = default,
            global::OpenRouter.ImageGenerationRequestResponseFormat? responseFormat = default,
            int? seed = default,
            string? sessionId = default,
            string? size = default,
            bool? stream = default,
            global::OpenRouter.TraceConfig? trace = default,
            string? user = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}