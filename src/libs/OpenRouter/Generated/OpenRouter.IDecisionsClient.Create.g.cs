#nullable enable

namespace OpenRouter
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Submit a Decisions request<br/>
        /// Asks a Decisions model typed questions about the content in `state` and returns one typed answer per question. Every `/api/alpha/decisions` body works here unchanged; the [Decisions guide](/docs/guides/features/decisions) walks through each question type.<br/>
        /// ### Question types<br/>
        /// | `type` | Answer |<br/>
        /// | --- | --- |<br/>
        /// | `noul` | Probability the statement is true |<br/>
        /// | `predicate` | Same as `noul` |<br/>
        /// | `choice` | Winning key and probabilities |<br/>
        /// | `score` | Expected score and probabilities |<br/>
        /// | `box` | Bounding box in an image |<br/>
        /// | `extract_text` | String |<br/>
        /// | `extract_number` | Number |<br/>
        /// | `extract_date` | ISO date |<br/>
        /// | `extract_time` | Time of day |<br/>
        /// | `extract_datetime` | ISO date and time |<br/>
        /// | `extract_duration` | Length of time |<br/>
        /// | `extract_estimate` | Number or date distribution |<br/>
        /// | `extract_forecast` | One estimate per step |<br/>
        /// | `multi_extract_text` | List of strings |<br/>
        /// | `multi_extract_number` | List of numbers |<br/>
        /// | `multi_extract_date` | List of ISO dates |<br/>
        /// `extract_*` and `multi_extract_*` questions take their settings in `criteria`. A value answer's `value` is `null` when the probability of no answer passes `criteria.null_threshold`, and `choice` and `score` answers can omit `probabilities`.<br/>
        /// ### Mixed requests<br/>
        /// A request that mixes value questions with `noul`, `predicate`, `choice`, `score` or `box` runs as one generation on an endpoint that serves both. The answers are merged, usage is summed, and the request succeeds or fails as a whole. See [Mixed requests](/docs/guides/features/decisions#mixed-requests).<br/>
        /// ### Errors<br/>
        /// A question type, setting or asset the endpoint cannot serve fails with `400` before anything is sent upstream. A failed request is not billed. See [Capability errors](/docs/guides/features/decisions#capability-errors).
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.DecisionsV1Response> CreateAsync(

            global::OpenRouter.DecisionsV1Request request,
            string? idempotencyKey = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit a Decisions request<br/>
        /// Asks a Decisions model typed questions about the content in `state` and returns one typed answer per question. Every `/api/alpha/decisions` body works here unchanged; the [Decisions guide](/docs/guides/features/decisions) walks through each question type.<br/>
        /// ### Question types<br/>
        /// | `type` | Answer |<br/>
        /// | --- | --- |<br/>
        /// | `noul` | Probability the statement is true |<br/>
        /// | `predicate` | Same as `noul` |<br/>
        /// | `choice` | Winning key and probabilities |<br/>
        /// | `score` | Expected score and probabilities |<br/>
        /// | `box` | Bounding box in an image |<br/>
        /// | `extract_text` | String |<br/>
        /// | `extract_number` | Number |<br/>
        /// | `extract_date` | ISO date |<br/>
        /// | `extract_time` | Time of day |<br/>
        /// | `extract_datetime` | ISO date and time |<br/>
        /// | `extract_duration` | Length of time |<br/>
        /// | `extract_estimate` | Number or date distribution |<br/>
        /// | `extract_forecast` | One estimate per step |<br/>
        /// | `multi_extract_text` | List of strings |<br/>
        /// | `multi_extract_number` | List of numbers |<br/>
        /// | `multi_extract_date` | List of ISO dates |<br/>
        /// `extract_*` and `multi_extract_*` questions take their settings in `criteria`. A value answer's `value` is `null` when the probability of no answer passes `criteria.null_threshold`, and `choice` and `score` answers can omit `probabilities`.<br/>
        /// ### Mixed requests<br/>
        /// A request that mixes value questions with `noul`, `predicate`, `choice`, `score` or `box` runs as one generation on an endpoint that serves both. The answers are merged, usage is summed, and the request succeeds or fails as a whole. See [Mixed requests](/docs/guides/features/decisions#mixed-requests).<br/>
        /// ### Errors<br/>
        /// A question type, setting or asset the endpoint cannot serve fails with `400` before anything is sent upstream. A failed request is not billed. See [Capability errors](/docs/guides/features/decisions#capability-errors).
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.DecisionsV1Response>> CreateAsResponseAsync(

            global::OpenRouter.DecisionsV1Request request,
            string? idempotencyKey = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit a Decisions request<br/>
        /// Asks a Decisions model typed questions about the content in `state` and returns one typed answer per question. Every `/api/alpha/decisions` body works here unchanged; the [Decisions guide](/docs/guides/features/decisions) walks through each question type.<br/>
        /// ### Question types<br/>
        /// | `type` | Answer |<br/>
        /// | --- | --- |<br/>
        /// | `noul` | Probability the statement is true |<br/>
        /// | `predicate` | Same as `noul` |<br/>
        /// | `choice` | Winning key and probabilities |<br/>
        /// | `score` | Expected score and probabilities |<br/>
        /// | `box` | Bounding box in an image |<br/>
        /// | `extract_text` | String |<br/>
        /// | `extract_number` | Number |<br/>
        /// | `extract_date` | ISO date |<br/>
        /// | `extract_time` | Time of day |<br/>
        /// | `extract_datetime` | ISO date and time |<br/>
        /// | `extract_duration` | Length of time |<br/>
        /// | `extract_estimate` | Number or date distribution |<br/>
        /// | `extract_forecast` | One estimate per step |<br/>
        /// | `multi_extract_text` | List of strings |<br/>
        /// | `multi_extract_number` | List of numbers |<br/>
        /// | `multi_extract_date` | List of ISO dates |<br/>
        /// `extract_*` and `multi_extract_*` questions take their settings in `criteria`. A value answer's `value` is `null` when the probability of no answer passes `criteria.null_threshold`, and `choice` and `score` answers can omit `probabilities`.<br/>
        /// ### Mixed requests<br/>
        /// A request that mixes value questions with `noul`, `predicate`, `choice`, `score` or `box` runs as one generation on an endpoint that serves both. The answers are merged, usage is summed, and the request succeeds or fails as a whole. See [Mixed requests](/docs/guides/features/decisions#mixed-requests).<br/>
        /// ### Errors<br/>
        /// A question type, setting or asset the endpoint cannot serve fails with `400` before anything is sent upstream. A failed request is not billed. See [Capability errors](/docs/guides/features/decisions#capability-errors).
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="assets">
        /// Assets keyed by reference string. Value questions read images and PDFs from here. Write a reference wherever the asset belongs in `state` or a question `instructions`; every asset must be referenced at least once. A value-only request with an empty or omitted `state` is the exception: its assets are read without a reference. `noul`, `choice`, `score` and `box` questions also receive the assets referenced in `state` or in their own `instructions` or `criteria`, and those assets must be PNG or JPEG; an asset referenced only by value questions can be a PDF. When value questions carry two or more assets, an object or array `state` cannot name an asset as a whole value (for example `{"receipt": "receipt_a"}`), because the extractor reads images by position and cannot map the key; that returns 400. Name it inside a string `state` or a question `instructions` instead.
        /// </param>
        /// <param name="model"></param>
        /// <param name="provider"></param>
        /// <param name="questions">
        /// Questions keyed by name; each answer is returned under the same key.
        /// </param>
        /// <param name="referenceDate">
        /// ISO date that anchors dates written without a year in `extract_date`, `extract_datetime` and `multi_extract_date` answers. Other question types do not read it.
        /// </param>
        /// <param name="sessionId">
        /// A unique identifier for grouping related requests (e.g., a conversation or agent workflow). Used for observability grouping in Broadcast and private logging; never sent to the provider. If provided in both the request body and the x-session-id header, the body value takes precedence. Maximum of 256 characters.<br/>
        /// Example: session-1234
        /// </param>
        /// <param name="state">
        /// The content to evaluate: a plain string, or a JSON object or array of related context. Required when any question is `noul`, `choice`, `score` or `box`: omitting it then returns 400. A request whose questions are all value questions may omit it when it carries assets. Value questions read an object or array `state` as its JSON serialization, so their span offsets index that string, not the original field values; inline `image_url`, `input_audio` and `video_url` parts are not read by value questions and are rejected with 400.
        /// </param>
        /// <param name="trace">
        /// Metadata for observability and tracing. Known keys (trace_id, trace_name, span_name, generation_name, parent_span_id) have special handling. Additional keys are passed through as custom metadata to configured broadcast destinations.<br/>
        /// Example: {"trace_id":"trace-abc123","trace_name":"my-app-trace"}
        /// </param>
        /// <param name="user"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.DecisionsV1Response> CreateAsync(
            string model,
            object questions,
            string? idempotencyKey = default,
            global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ExtractionAsset>? assets = default,
            global::OpenRouter.AllOf<global::OpenRouter.ProviderPreferences, object>? provider = default,
            string? referenceDate = default,
            string? sessionId = default,
            global::OpenRouter.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? state = default,
            global::OpenRouter.TraceConfig? trace = default,
            string? user = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}