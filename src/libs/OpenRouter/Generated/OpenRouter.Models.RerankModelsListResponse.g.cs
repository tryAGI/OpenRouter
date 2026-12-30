#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// List of available rerank models<br/>
    /// Example: {"data":[{"architecture":{"input_modalities":["text"],"instruct_type":"chatml","modality":"text-\u003Etext","output_modalities":["text"],"tokenizer":"GPT"},"canonical_slug":"openai/gpt-4","context_length":8192,"created":1692901234,"default_parameters":null,"description":"GPT-4 is a large multimodal model that can solve difficult problems with greater accuracy.","endpoints":["/api/v1/chat/completions","/api/v1/completions","/api/v1/messages","/api/v1/responses"],"expiration_date":null,"id":"openai/gpt-4","is_open_weight":false,"knowledge_cutoff":null,"links":{"details":"/api/v1/models/openai/gpt-4/endpoints"},"name":"GPT-4","per_request_limits":null,"pricing":{"completion":"0.00006","image":"0","prompt":"0.00003","request":"0"},"pricing_entries":[{"billable":"input_text","cost_usd":0.00003,"unit":"token"},{"billable":"output_text","cost_usd":0.00006,"unit":"token"}],"supported_parameters":["temperature","top_p","max_tokens"],"supported_voices":null,"top_provider":{"context_length":8192,"is_moderated":true,"max_completion_tokens":4096}}],"links":{"next":"/api/v1/models?offset=500\u0026limit=500"},"total_count":150}
    /// </summary>
    public readonly partial struct RerankModelsListResponse : global::System.IEquatable<RerankModelsListResponse>
    {
        /// <summary>
        /// List of available models<br/>
        /// Example: {"data":[{"architecture":{"input_modalities":["text"],"instruct_type":"chatml","modality":"text-\u003Etext","output_modalities":["text"],"tokenizer":"GPT"},"canonical_slug":"openai/gpt-4","context_length":8192,"created":1692901234,"default_parameters":null,"description":"GPT-4 is a large multimodal model that can solve difficult problems with greater accuracy.","endpoints":["/api/v1/chat/completions","/api/v1/completions","/api/v1/messages","/api/v1/responses"],"expiration_date":null,"id":"openai/gpt-4","is_open_weight":false,"knowledge_cutoff":null,"links":{"details":"/api/v1/models/openai/gpt-4/endpoints"},"name":"GPT-4","per_request_limits":null,"pricing":{"completion":"0.00006","image":"0","prompt":"0.00003","request":"0"},"pricing_entries":[{"billable":"input_text","cost_usd":0.00003,"unit":"token"},{"billable":"output_text","cost_usd":0.00006,"unit":"token"}],"supported_parameters":["temperature","top_p","max_tokens"],"supported_voices":null,"top_provider":{"context_length":8192,"is_moderated":true,"max_completion_tokens":4096}}],"links":{"next":"/api/v1/models?offset=500\u0026limit=500"},"total_count":150}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ModelsListResponse? ModelsListResponse { get; init; }
#else
        public global::OpenRouter.ModelsListResponse? ModelsListResponse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelsListResponse))]
#endif
        public bool IsModelsListResponse => ModelsListResponse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelsListResponse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ModelsListResponse? value)
        {
            value = ModelsListResponse;
            return IsModelsListResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ModelsListResponse PickModelsListResponse() => ModelsListResponse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelsListResponse' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.RerankModelsListResponseVariant2? RerankModelsListResponseVariant2 { get; init; }
#else
        public global::OpenRouter.RerankModelsListResponseVariant2? RerankModelsListResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RerankModelsListResponseVariant2))]
#endif
        public bool IsRerankModelsListResponseVariant2 => RerankModelsListResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRerankModelsListResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.RerankModelsListResponseVariant2? value)
        {
            value = RerankModelsListResponseVariant2;
            return IsRerankModelsListResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.RerankModelsListResponseVariant2 PickRerankModelsListResponseVariant2() => RerankModelsListResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RerankModelsListResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator RerankModelsListResponse(global::OpenRouter.ModelsListResponse value) => new RerankModelsListResponse((global::OpenRouter.ModelsListResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ModelsListResponse?(RerankModelsListResponse @this) => @this.ModelsListResponse;

        /// <summary>
        ///
        /// </summary>
        public RerankModelsListResponse(global::OpenRouter.ModelsListResponse? value)
        {
            ModelsListResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static RerankModelsListResponse FromModelsListResponse(global::OpenRouter.ModelsListResponse? value) => new RerankModelsListResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator RerankModelsListResponse(global::OpenRouter.RerankModelsListResponseVariant2 value) => new RerankModelsListResponse((global::OpenRouter.RerankModelsListResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.RerankModelsListResponseVariant2?(RerankModelsListResponse @this) => @this.RerankModelsListResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public RerankModelsListResponse(global::OpenRouter.RerankModelsListResponseVariant2? value)
        {
            RerankModelsListResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static RerankModelsListResponse FromRerankModelsListResponseVariant2(global::OpenRouter.RerankModelsListResponseVariant2? value) => new RerankModelsListResponse(value);

        /// <summary>
        ///
        /// </summary>
        public RerankModelsListResponse(
            global::OpenRouter.ModelsListResponse? modelsListResponse,
            global::OpenRouter.RerankModelsListResponseVariant2? rerankModelsListResponseVariant2
            )
        {
            ModelsListResponse = modelsListResponse;
            RerankModelsListResponseVariant2 = rerankModelsListResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            RerankModelsListResponseVariant2 as object ??
            ModelsListResponse as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ModelsListResponse?.ToString() ??
            RerankModelsListResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsModelsListResponse && IsRerankModelsListResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.ModelsListResponse, TResult>? modelsListResponse = null,
            global::System.Func<global::OpenRouter.RerankModelsListResponseVariant2, TResult>? rerankModelsListResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ModelsListResponse is { } __value0 && modelsListResponse != null)
            {
                return modelsListResponse(__value0);
            }
            else if (RerankModelsListResponseVariant2 is { } __value1 && rerankModelsListResponseVariant2 != null)
            {
                return rerankModelsListResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.ModelsListResponse>? modelsListResponse = null,

            global::System.Action<global::OpenRouter.RerankModelsListResponseVariant2>? rerankModelsListResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ModelsListResponse is { } __value0)
            {
                modelsListResponse?.Invoke(__value0);
            }
            else if (RerankModelsListResponseVariant2 is { } __value1)
            {
                rerankModelsListResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.ModelsListResponse>? modelsListResponse = null,
            global::System.Action<global::OpenRouter.RerankModelsListResponseVariant2>? rerankModelsListResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ModelsListResponse is { } __value0)
            {
                modelsListResponse?.Invoke(__value0);
            }
            else if (RerankModelsListResponseVariant2 is { } __value1)
            {
                rerankModelsListResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ModelsListResponse,
                typeof(global::OpenRouter.ModelsListResponse),
                RerankModelsListResponseVariant2,
                typeof(global::OpenRouter.RerankModelsListResponseVariant2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(RerankModelsListResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ModelsListResponse?>.Default.Equals(ModelsListResponse, other.ModelsListResponse) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.RerankModelsListResponseVariant2?>.Default.Equals(RerankModelsListResponseVariant2, other.RerankModelsListResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(RerankModelsListResponse obj1, RerankModelsListResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<RerankModelsListResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(RerankModelsListResponse obj1, RerankModelsListResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is RerankModelsListResponse o && Equals(o);
        }
    }
}
