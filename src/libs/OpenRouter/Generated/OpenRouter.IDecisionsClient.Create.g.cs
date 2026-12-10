#nullable enable

namespace OpenRouter
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Submit a Decisions request<br/>
        /// Asks a Decisions model typed questions about the content in `state` and returns one typed answer per question. Every `/api/alpha/decisions` body works here unchanged. On top of `noul`, `choice`, `score` and `box`, a question can ask for a value (`extract_text`, `extract_number`, `extract_date`, `extract_time`, `extract_datetime`, `extract_duration`, `extract_estimate`), with its settings in `criteria`, and `multi_extract_text`, `multi_extract_number`, `multi_extract_date` and `multi_extract_estimate` (a forecast) return lists. `state` is a string, object or array for every question type, and may be omitted when every question is a value question and the request carries assets; value questions read images and PDFs from `assets`. A request that mixes value questions with `noul`, `choice`, `score` or `box` runs both and merges the answers, with summed usage. A type, setting or asset an endpoint cannot serve fails with `400` before anything is sent upstream; in a mixed request the two halves run in parallel, so when one half fails that way the other half can still run and be billed. Generated SDKs do not retry this operation automatically, since a retried mixed request runs both halves again.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.DecisionsV1Response> CreateAsync(

            global::OpenRouter.DecisionsV1Request request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit a Decisions request<br/>
        /// Asks a Decisions model typed questions about the content in `state` and returns one typed answer per question. Every `/api/alpha/decisions` body works here unchanged. On top of `noul`, `choice`, `score` and `box`, a question can ask for a value (`extract_text`, `extract_number`, `extract_date`, `extract_time`, `extract_datetime`, `extract_duration`, `extract_estimate`), with its settings in `criteria`, and `multi_extract_text`, `multi_extract_number`, `multi_extract_date` and `multi_extract_estimate` (a forecast) return lists. `state` is a string, object or array for every question type, and may be omitted when every question is a value question and the request carries assets; value questions read images and PDFs from `assets`. A request that mixes value questions with `noul`, `choice`, `score` or `box` runs both and merges the answers, with summed usage. A type, setting or asset an endpoint cannot serve fails with `400` before anything is sent upstream; in a mixed request the two halves run in parallel, so when one half fails that way the other half can still run and be billed. Generated SDKs do not retry this operation automatically, since a retried mixed request runs both halves again.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::OpenRouter.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::OpenRouter.AutoSDKHttpResponse<global::OpenRouter.DecisionsV1Response>> CreateAsResponseAsync(

            global::OpenRouter.DecisionsV1Request request,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit a Decisions request<br/>
        /// Asks a Decisions model typed questions about the content in `state` and returns one typed answer per question. Every `/api/alpha/decisions` body works here unchanged. On top of `noul`, `choice`, `score` and `box`, a question can ask for a value (`extract_text`, `extract_number`, `extract_date`, `extract_time`, `extract_datetime`, `extract_duration`, `extract_estimate`), with its settings in `criteria`, and `multi_extract_text`, `multi_extract_number`, `multi_extract_date` and `multi_extract_estimate` (a forecast) return lists. `state` is a string, object or array for every question type, and may be omitted when every question is a value question and the request carries assets; value questions read images and PDFs from `assets`. A request that mixes value questions with `noul`, `choice`, `score` or `box` runs both and merges the answers, with summed usage. A type, setting or asset an endpoint cannot serve fails with `400` before anything is sent upstream; in a mixed request the two halves run in parallel, so when one half fails that way the other half can still run and be billed. Generated SDKs do not retry this operation automatically, since a retried mixed request runs both halves again.
        /// </summary>
        /// <param name="assets">
        /// Assets keyed by reference string. Write a reference wherever the asset belongs in `state` or a question `instructions`; every asset must be referenced at least once. A value-only request with an empty or omitted `state` is the exception: its assets are read without a reference, as on `/api/alpha/extractions`. Requests with `noul`, `choice`, `score` or `box` questions follow `/api/alpha/decisions`, which takes PNG and JPEG assets only and always requires a reference. When value questions carry two or more assets, an object or array `state` cannot name an asset as a whole value (for example `{"receipt": "receipt_a"}`), because the extractor reads images by position and cannot map the key; that returns 400. Name it inside a string `state` or a question `instructions` instead.
        /// </param>
        /// <param name="model"></param>
        /// <param name="provider"></param>
        /// <param name="questions"></param>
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
            global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ExtractionAsset>? assets = default,
            global::OpenRouter.AllOf<global::OpenRouter.ProviderPreferences, object>? provider = default,
            string? sessionId = default,
            global::OpenRouter.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? state = default,
            global::OpenRouter.TraceConfig? trace = default,
            string? user = default,
            global::OpenRouter.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}