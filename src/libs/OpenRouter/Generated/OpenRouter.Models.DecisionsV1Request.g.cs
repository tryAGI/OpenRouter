
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionsV1Request
    {
        /// <summary>
        /// Assets keyed by reference string. Value questions read images and PDFs from here. Write a reference wherever the asset belongs in `state` or a question `instructions`; every asset must be referenced at least once. A value-only request with an empty or omitted `state` is the exception: its assets are read without a reference. `noul`, `choice`, `score` and `box` questions also receive the assets referenced in `state` or in their own `instructions` or `criteria`, and those assets must be PNG or JPEG; an asset referenced only by value questions can be a PDF. When value questions carry two or more assets, an object or array `state` cannot name an asset as a whole value (for example `{"receipt": "receipt_a"}`), because the extractor reads images by position and cannot map the key; that returns 400. Name it inside a string `state` or a question `instructions` instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assets")]
        public global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ExtractionAsset>? Assets { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AllOfJsonConverter<global::OpenRouter.ProviderPreferences, object>))]
        public global::OpenRouter.AllOf<global::OpenRouter.ProviderPreferences, object>? Provider { get; set; }

        /// <summary>
        /// Questions keyed by name; each answer is returned under the same key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Questions { get; set; }

        /// <summary>
        /// ISO date that anchors dates written without a year in `extract_date`, `extract_datetime` and `multi_extract_date` answers. Other question types do not read it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference_date")]
        public string? ReferenceDate { get; set; }

        /// <summary>
        /// A unique identifier for grouping related requests (e.g., a conversation or agent workflow). Used for observability grouping in Broadcast and private logging; never sent to the provider. If provided in both the request body and the x-session-id header, the body value takes precedence. Maximum of 256 characters.<br/>
        /// Example: session-1234
        /// </summary>
        /// <example>session-1234</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public string? SessionId { get; set; }

        /// <summary>
        /// The content to evaluate: a plain string, or a JSON object or array of related context. Required when any question is `noul`, `choice`, `score` or `box`: omitting it then returns 400. A request whose questions are all value questions may omit it when it carries assets. Value questions read an object or array `state` as its JSON serialization, so their span offsets index that string, not the original field values; inline `image_url`, `input_audio` and `video_url` parts are not read by value questions and are rejected with 400.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>))]
        public global::OpenRouter.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? State { get; set; }

        /// <summary>
        /// Metadata for observability and tracing. Known keys (trace_id, trace_name, span_name, generation_name, parent_span_id) have special handling. Additional keys are passed through as custom metadata to configured broadcast destinations.<br/>
        /// Example: {"trace_id":"trace-abc123","trace_name":"my-app-trace"}
        /// </summary>
        /// <example>{"trace_id":"trace-abc123","trace_name":"my-app-trace"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace")]
        public global::OpenRouter.TraceConfig? Trace { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user")]
        public string? User { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1Request" /> class.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="questions">
        /// Questions keyed by name; each answer is returned under the same key.
        /// </param>
        /// <param name="assets">
        /// Assets keyed by reference string. Value questions read images and PDFs from here. Write a reference wherever the asset belongs in `state` or a question `instructions`; every asset must be referenced at least once. A value-only request with an empty or omitted `state` is the exception: its assets are read without a reference. `noul`, `choice`, `score` and `box` questions also receive the assets referenced in `state` or in their own `instructions` or `criteria`, and those assets must be PNG or JPEG; an asset referenced only by value questions can be a PDF. When value questions carry two or more assets, an object or array `state` cannot name an asset as a whole value (for example `{"receipt": "receipt_a"}`), because the extractor reads images by position and cannot map the key; that returns 400. Name it inside a string `state` or a question `instructions` instead.
        /// </param>
        /// <param name="provider"></param>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsV1Request(
            string model,
            object questions,
            global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ExtractionAsset>? assets,
            global::OpenRouter.AllOf<global::OpenRouter.ProviderPreferences, object>? provider,
            string? referenceDate,
            string? sessionId,
            global::OpenRouter.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? state,
            global::OpenRouter.TraceConfig? trace,
            string? user)
        {
            this.Assets = assets;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Provider = provider;
            this.Questions = questions ?? throw new global::System.ArgumentNullException(nameof(questions));
            this.ReferenceDate = referenceDate;
            this.SessionId = sessionId;
            this.State = state;
            this.Trace = trace;
            this.User = user;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsV1Request" /> class.
        /// </summary>
        public DecisionsV1Request()
        {
        }

    }
}