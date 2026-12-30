#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// List of embeddings models available through the embeddings API<br/>
    /// Example: {"data":[{"architecture":{"input_modalities":["text"],"instruct_type":null,"modality":"text-\u003Eembeddings","output_modalities":["embeddings"],"tokenizer":"GPT"},"canonical_slug":"openai/text-embedding-3-small","context_length":8192,"created":1692901234,"default_parameters":null,"description":"OpenAI text embedding model optimized for performance.","endpoints":["/api/v1/embeddings"],"expiration_date":null,"id":"openai/text-embedding-3-small","input_modalities":[{"supported_inputs":{"max_context_length":{"unit":"token","value":8192}},"type":"text"}],"is_open_weight":false,"knowledge_cutoff":null,"links":{"details":"/api/v1/models/openai/text-embedding-3-small/endpoints"},"name":"Text Embedding 3 Small","output_modalities":[{"supported_parameters":{"encoding_format":{"type":"enum","values":["float","base64"]}},"type":"embeddings"}],"per_request_limits":null,"pricing":{"completion":"0","image":"0","prompt":"0.00000002","request":"0"},"pricing_entries":[{"billable":"input_text","cost_usd":2E-8,"unit":"token"}],"supported_parameters":[],"supported_voices":null,"top_provider":{"context_length":8192,"is_moderated":false,"max_completion_tokens":null}}],"links":{"next":null},"total_count":1}
    /// </summary>
    public readonly partial struct EmbeddingsModelsListResponse : global::System.IEquatable<EmbeddingsModelsListResponse>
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
        public global::OpenRouter.EmbeddingsModelsListResponseVariant2? EmbeddingsModelsListResponseVariant2 { get; init; }
#else
        public global::OpenRouter.EmbeddingsModelsListResponseVariant2? EmbeddingsModelsListResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EmbeddingsModelsListResponseVariant2))]
#endif
        public bool IsEmbeddingsModelsListResponseVariant2 => EmbeddingsModelsListResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEmbeddingsModelsListResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.EmbeddingsModelsListResponseVariant2? value)
        {
            value = EmbeddingsModelsListResponseVariant2;
            return IsEmbeddingsModelsListResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.EmbeddingsModelsListResponseVariant2 PickEmbeddingsModelsListResponseVariant2() => EmbeddingsModelsListResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EmbeddingsModelsListResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator EmbeddingsModelsListResponse(global::OpenRouter.ModelsListResponse value) => new EmbeddingsModelsListResponse((global::OpenRouter.ModelsListResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ModelsListResponse?(EmbeddingsModelsListResponse @this) => @this.ModelsListResponse;

        /// <summary>
        ///
        /// </summary>
        public EmbeddingsModelsListResponse(global::OpenRouter.ModelsListResponse? value)
        {
            ModelsListResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EmbeddingsModelsListResponse FromModelsListResponse(global::OpenRouter.ModelsListResponse? value) => new EmbeddingsModelsListResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EmbeddingsModelsListResponse(global::OpenRouter.EmbeddingsModelsListResponseVariant2 value) => new EmbeddingsModelsListResponse((global::OpenRouter.EmbeddingsModelsListResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.EmbeddingsModelsListResponseVariant2?(EmbeddingsModelsListResponse @this) => @this.EmbeddingsModelsListResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public EmbeddingsModelsListResponse(global::OpenRouter.EmbeddingsModelsListResponseVariant2? value)
        {
            EmbeddingsModelsListResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EmbeddingsModelsListResponse FromEmbeddingsModelsListResponseVariant2(global::OpenRouter.EmbeddingsModelsListResponseVariant2? value) => new EmbeddingsModelsListResponse(value);

        /// <summary>
        ///
        /// </summary>
        public EmbeddingsModelsListResponse(
            global::OpenRouter.ModelsListResponse? modelsListResponse,
            global::OpenRouter.EmbeddingsModelsListResponseVariant2? embeddingsModelsListResponseVariant2
            )
        {
            ModelsListResponse = modelsListResponse;
            EmbeddingsModelsListResponseVariant2 = embeddingsModelsListResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            EmbeddingsModelsListResponseVariant2 as object ??
            ModelsListResponse as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ModelsListResponse?.ToString() ??
            EmbeddingsModelsListResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsModelsListResponse && IsEmbeddingsModelsListResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.ModelsListResponse, TResult>? modelsListResponse = null,
            global::System.Func<global::OpenRouter.EmbeddingsModelsListResponseVariant2, TResult>? embeddingsModelsListResponseVariant2 = null,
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
            else if (EmbeddingsModelsListResponseVariant2 is { } __value1 && embeddingsModelsListResponseVariant2 != null)
            {
                return embeddingsModelsListResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.ModelsListResponse>? modelsListResponse = null,

            global::System.Action<global::OpenRouter.EmbeddingsModelsListResponseVariant2>? embeddingsModelsListResponseVariant2 = null,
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
            else if (EmbeddingsModelsListResponseVariant2 is { } __value1)
            {
                embeddingsModelsListResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.ModelsListResponse>? modelsListResponse = null,
            global::System.Action<global::OpenRouter.EmbeddingsModelsListResponseVariant2>? embeddingsModelsListResponseVariant2 = null,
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
            else if (EmbeddingsModelsListResponseVariant2 is { } __value1)
            {
                embeddingsModelsListResponseVariant2?.Invoke(__value1);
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
                EmbeddingsModelsListResponseVariant2,
                typeof(global::OpenRouter.EmbeddingsModelsListResponseVariant2),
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
        public bool Equals(EmbeddingsModelsListResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ModelsListResponse?>.Default.Equals(ModelsListResponse, other.ModelsListResponse) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.EmbeddingsModelsListResponseVariant2?>.Default.Equals(EmbeddingsModelsListResponseVariant2, other.EmbeddingsModelsListResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(EmbeddingsModelsListResponse obj1, EmbeddingsModelsListResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<EmbeddingsModelsListResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(EmbeddingsModelsListResponse obj1, EmbeddingsModelsListResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is EmbeddingsModelsListResponse o && Equals(o);
        }
    }
}
