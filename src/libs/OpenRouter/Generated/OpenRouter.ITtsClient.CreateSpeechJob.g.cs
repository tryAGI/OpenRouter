#nullable enable

namespace OpenRouter
{
    public partial interface ITtsClient
    {
        /// <summary>
        /// Create a speech generation job<br/>
        /// Submits an asynchronous speech generation job and returns `202` with a job (`SpeechGenerationJobResponse`) as soon as it is accepted. Poll `GET /audio/speech/jobs/{jobId}` (the returned `polling_url`) until `status` is `completed` or `failed`. The body is the `POST /audio/speech` body. The audio is always delivered as a signed download URL (`output_delivery` is treated as `url`), so the request is rejected with a 400 when a URL cannot be issued for the caller: zero data retention (`provider.zdr`, or any zero-data-retention setting on the account or its guardrails, even one the synchronous request would not apply), or no workspace to store the audio in. `stream_format: "sse"`, `timestamp_granularities` and `separate_tracks` are also rejected, since a job returns one audio URL only. A job fails if the audio cannot be stored. A job that is still running after 15 minutes is cancelled and fails; results stay readable for 24 hours. An identical retry within 24 hours of acceptance returns the original 202 receipt, not current job status. An in-progress submission returns 409 for up to 15 minutes; an unresolved outcome then returns 503 for the rest of the claim window (24 hours from the pending deadline). Reusing a key with a different valid request returns 422.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.SpeechGenerationJobResponse> CreateSpeechJobAsync(

            global::OpenRouter.SpeechRequest request,
            string? idempotencyKey = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a speech generation job<br/>
        /// Submits an asynchronous speech generation job and returns `202` with a job (`SpeechGenerationJobResponse`) as soon as it is accepted. Poll `GET /audio/speech/jobs/{jobId}` (the returned `polling_url`) until `status` is `completed` or `failed`. The body is the `POST /audio/speech` body. The audio is always delivered as a signed download URL (`output_delivery` is treated as `url`), so the request is rejected with a 400 when a URL cannot be issued for the caller: zero data retention (`provider.zdr`, or any zero-data-retention setting on the account or its guardrails, even one the synchronous request would not apply), or no workspace to store the audio in. `stream_format: "sse"`, `timestamp_granularities` and `separate_tracks` are also rejected, since a job returns one audio URL only. A job fails if the audio cannot be stored. A job that is still running after 15 minutes is cancelled and fails; results stay readable for 24 hours. An identical retry within 24 hours of acceptance returns the original 202 receipt, not current job status. An in-progress submission returns 409 for up to 15 minutes; an unresolved outcome then returns 503 for the rest of the claim window (24 hours from the pending deadline). Reusing a key with a different valid request returns 422.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.SpeechGenerationJobResponse>> CreateSpeechJobAsResponseAsync(

            global::OpenRouter.SpeechRequest request,
            string? idempotencyKey = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a speech generation job<br/>
        /// Submits an asynchronous speech generation job and returns `202` with a job (`SpeechGenerationJobResponse`) as soon as it is accepted. Poll `GET /audio/speech/jobs/{jobId}` (the returned `polling_url`) until `status` is `completed` or `failed`. The body is the `POST /audio/speech` body. The audio is always delivered as a signed download URL (`output_delivery` is treated as `url`), so the request is rejected with a 400 when a URL cannot be issued for the caller: zero data retention (`provider.zdr`, or any zero-data-retention setting on the account or its guardrails, even one the synchronous request would not apply), or no workspace to store the audio in. `stream_format: "sse"`, `timestamp_granularities` and `separate_tracks` are also rejected, since a job returns one audio URL only. A job fails if the audio cannot be stored. A job that is still running after 15 minutes is cancelled and fails; results stay readable for 24 hours. An identical retry within 24 hours of acceptance returns the original 202 receipt, not current job status. An in-progress submission returns 409 for up to 15 minutes; an unresolved outcome then returns 503 for the rest of the claim window (24 hours from the pending deadline). Reusing a key with a different valid request returns 422.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="input">
        /// Text to synthesize, or a list of turns for multi-speaker input. Each turn has its own text, voice, and instructions. Multi-speaker input is supported by Gemini TTS models, by Fish Audio models other than S1, and by Speechify dialogue models.<br/>
        /// Example: Hello world
        /// </param>
        /// <param name="inputReferences">
        /// Reference content for stateless voice cloning or voice design. Audio mode: one to three `input_audio` parts, each optionally paired with a `text` part carrying its transcript (a single clip accepts its transcript before or after it; with multiple clips each transcript immediately follows its clip), plus at most one `image_url` part as a scene image on providers that condition the cloned voice on its setting; only routed to endpoints that support voice cloning (and multiple references or image references when those parts are sent). Image mode: exactly one `image_url` part; only routed to endpoints that support image references. Video mode: exactly one `video_url` part with a public http(s) URL, optionally with one to three `input_audio` parts (and their `text` transcripts) grouped as in audio mode, and no `image_url` part; Seed Audio 1.5 ignores those transcripts, so the words the voices speak go in `input`; only routed to endpoints that support video references (and voice cloning when clips are sent, plus multiple references for two or three clips). An empty array is treated as no reference.<br/>
        /// Example: [{"input_audio":{"data":"data:audio/wav;base64,UklGRuQXDABXQVZF..."},"type":"input_audio"}, {"text":"I used to rule the world.","type":"text"}]
        /// </param>
        /// <param name="instructions">
        /// Delivery instructions for the whole request, such as tone, pacing, or emotion. For the selected endpoint in the [Speech Models API](https://openrouter.ai/docs/guides/overview/multimodal/tts#via-the-speech-models-api), look for `supported_parameters.instructions` in the `output_modalities` entry with `type: speech`.<br/>
        /// Example: Speak in a warm and friendly tone.
        /// </param>
        /// <param name="model">
        /// TTS model identifier<br/>
        /// Example: mistralai/voxtral-mini-tts-2603
        /// </param>
        /// <param name="outputDelivery">
        /// `stream` (default) streams the audio bytes directly in the response body (returns inline base64 JSON when `timestamp_granularities` is nonempty and `stream_format` is `"audio"`, or `text/event-stream` events when `stream_format` is `"sse"`). `url` stores the generated audio in OpenRouter storage and returns a JSON response with a signed download `url`, `expires_at`, and `media_type` (plus `words` and/or `characters` when `timestamp_granularities` is nonempty). The URL is a bearer link: anyone holding it can download the audio until it expires, up to 24 hours after the audio was stored (use `expires_at`); the stored copy is deleted by the storage lifecycle within the following day. When a URL cannot be issued (zero-data-retention via account settings, guardrails, `provider.zdr`, or a ZDR endpoint; no workspace; or storage failure), untimed requests fall back to streaming raw audio bytes (except on a storage failure for responses larger than 10 MiB, which returns an error), and timed requests fall back to inline base64 JSON (`{audio, media_type, words?, characters?}`) with no `url`.<br/>
        /// Example: stream
        /// </param>
        /// <param name="provider">
        /// Provider configuration: provider routing preferences (`order`, `only`, `ignore`, `allow_fallbacks`), data policy routing preferences (`zdr`, `data_collection`) and provider-specific passthrough options
        /// </param>
        /// <param name="responseFormat">
        /// Audio output format. Defaults to `pcm`, or to `mp3` when `timestamp_granularities` is nonempty.<br/>
        /// Example: pcm
        /// </param>
        /// <param name="separateTracks">
        /// Split one existing audio clip into separate tracks (speech, sound effects, background music) instead of generating speech. Requires exactly one `input_audio` part in `input_references` and no other parts, `voice` or `timestamp_granularities`, and `speed` omitted or `1`; `input` describes how to split the clip (for example "all speech in one track, background music in one track, all sound effects in one track"). The response is always JSON (`SpeechSeparatedTracksResponse`): `{tracks: [{type, description, audio, media_type}]}` with base64 audio, or `url` and `expires_at` per track when `output_delivery` is `url`. The audio defaults to `mp3` unless `response_format` is set. The whole output is buffered and capped at 10 MiB of decoded audio across all tracks inline, or 32 MiB with `url` delivery. With `output_delivery: "url"`, tracks fall back to inline base64 `audio` (no `url`) under the 10 MiB inline cap when a signed URL cannot be issued (zero-data-retention, missing workspace, or storage failure), so the 32 MiB cap only applies when storage is available. Only routed to endpoints that price track separation (`supported_parameters.separate_tracks` on the speech models list). Generated SDKs type the 200 response as binary audio; call the HTTP endpoint directly and parse the JSON.<br/>
        /// Example: true
        /// </param>
        /// <param name="sessionId">
        /// A unique identifier for grouping related requests (e.g., a conversation or agent workflow). Used for observability grouping in Broadcast and private logging; never sent to the provider. If provided in both the request body and the x-session-id header, the body value takes precedence. Maximum of 256 characters.<br/>
        /// Example: session-1234
        /// </param>
        /// <param name="speed">
        /// Playback speed multiplier. Honored by models that support it (e.g. OpenAI TTS). Other providers either ignore it or return a 400 for a non-default value when the model has no speed control.<br/>
        /// Example: 1
        /// </param>
        /// <param name="streamFormat">
        /// Wire framing for inline responses. `audio` (default) returns raw audio bytes (or a buffered JSON envelope when `timestamp_granularities` is nonempty). `sse` streams `text/event-stream` events (`speech.audio.delta`, `speech.timestamps.delta` when `timestamp_granularities` is nonempty, `speech.audio.done`, and `error` on mid-stream failure) with the effective audio media type in `X-Audio-Media-Type`. Cannot be combined with `output_delivery: "url"`. Only routed to endpoints that advertise `sse` in `supported_parameters.stream_format` (and every requested granularity when `timestamp_granularities` is nonempty). Generated SDKs still type the 200 response as binary audio for compatibility; when using `stream_format: "sse"`, call the HTTP endpoint directly and parse `text/event-stream`.<br/>
        /// Example: audio
        /// </param>
        /// <param name="timestampGranularities">
        /// Timings to return with the audio. With the default `stream_format: "audio"`, the response is buffered JSON instead of raw audio bytes: `{audio, media_type, words?, characters?}` with base64 audio, or `{url, expires_at, media_type, words?, characters?}` when `output_delivery` is `url`. If a signed URL cannot be issued (ZDR, no workspace, or storage failure), timed `url` requests fall back to the inline `{audio, media_type, ...}` envelope with no `url`. Buffered timed responses are sent once the whole audio is generated and are capped at 10 MiB of decoded audio (the provider timed response, including its alignment data, is capped too); longer outputs return an error, so use a shorter input, a smaller audio format, or `stream_format: "sse"`. With `stream_format: "sse"`, the response is `text/event-stream` (`speech.audio.delta`, `speech.timestamps.delta`, `speech.audio.done`, and `error` on mid-stream failure) with the effective audio media type in `X-Audio-Media-Type` and no 10 MiB cap. The audio defaults to `mp3` unless `response_format` is set. Each timing entry is `{text, start, end}` in seconds. Only routed to endpoints that support every requested granularity for the requested `stream_format`. Generated SDKs still type the 200 response as binary audio for compatibility; call the HTTP endpoint directly and parse JSON (for `stream_format: "audio"`) or `text/event-stream` (for `stream_format: "sse"`). An empty array is treated as no timings.<br/>
        /// Example: [word]
        /// </param>
        /// <param name="trace">
        /// Metadata for observability and tracing. Known keys (trace_id, trace_name, span_name, generation_name, parent_span_id) have special handling. Additional keys are passed through as custom metadata to configured broadcast destinations.<br/>
        /// Example: {"trace_id":"trace-abc123","trace_name":"my-app-trace"}
        /// </param>
        /// <param name="user">
        /// A unique identifier representing your end-user. Forwarded to Broadcast and private logging as the end-user id; never sent to the provider.<br/>
        /// Example: user-1234
        /// </param>
        /// <param name="voice">
        /// Voice identifier (provider-specific). Required by most providers; only Seed Audio, HeyGen, Fish Audio, AssemblyAI, Speechify, Qwen-Audio 3.1 TTS Next accept requests without it. Qwen-Audio 3.1 TTS Next ignores it; describe the speaker in `input` instead.<br/>
        /// Example: en_paul_neutral
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.SpeechGenerationJobResponse> CreateSpeechJobAsync(
            global::OpenRouter.SpeechInput input,
            string model,
            string? idempotencyKey = default,
            global::System.Collections.Generic.IList<global::OpenRouter.SpeechInputReference>? inputReferences = default,
            string? instructions = default,
            global::OpenRouter.SpeechRequestOutputDelivery? outputDelivery = default,
            global::OpenRouter.SpeechRequestProvider? provider = default,
            global::OpenRouter.SpeechRequestResponseFormat? responseFormat = default,
            bool? separateTracks = default,
            string? sessionId = default,
            double? speed = default,
            global::OpenRouter.SpeechRequestStreamFormat? streamFormat = default,
            global::System.Collections.Generic.IList<global::OpenRouter.SpeechRequestTimestampGranularitie>? timestampGranularities = default,
            global::OpenRouter.TraceConfig? trace = default,
            string? user = default,
            string? voice = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}