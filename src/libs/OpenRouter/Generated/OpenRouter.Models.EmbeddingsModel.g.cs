#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// An embeddings model available on OpenRouter<br/>
    /// Example: {"architecture":{"input_modalities":["text"],"instruct_type":null,"modality":"text-\u003Eembeddings","output_modalities":["embeddings"],"tokenizer":"GPT"},"canonical_slug":"openai/text-embedding-3-small","context_length":8192,"created":1692901234,"default_parameters":null,"description":"OpenAI text embedding model optimized for performance.","endpoints":["/api/v1/embeddings"],"expiration_date":null,"id":"openai/text-embedding-3-small","input_modalities":[{"supported_inputs":{"max_context_length":{"unit":"token","value":8192}},"type":"text"}],"is_open_weight":false,"knowledge_cutoff":null,"links":{"details":"/api/v1/models/openai/text-embedding-3-small/endpoints"},"name":"Text Embedding 3 Small","output_modalities":[{"supported_parameters":{"encoding_format":{"type":"enum","values":["float","base64"]}},"type":"embeddings"}],"per_request_limits":null,"pricing":{"completion":"0","image":"0","prompt":"0.00000002","request":"0"},"pricing_entries":[{"billable":"input_text","cost_usd":2E-8,"unit":"token"}],"supported_parameters":[],"supported_voices":null,"top_provider":{"context_length":8192,"is_moderated":false,"max_completion_tokens":null}}
    /// </summary>
    public readonly partial struct EmbeddingsModel : global::System.IEquatable<EmbeddingsModel>
    {
        /// <summary>
        /// Information about an AI model available on OpenRouter<br/>
        /// Example: {"architecture":{"input_modalities":["text"],"instruct_type":"chatml","modality":"text-\u003Etext","output_modalities":["text"],"tokenizer":"GPT"},"canonical_slug":"openai/gpt-4","context_length":8192,"created":1692901234,"default_parameters":null,"description":"GPT-4 is a large multimodal model that can solve difficult problems with greater accuracy.","endpoints":["/api/v1/chat/completions","/api/v1/completions","/api/v1/messages","/api/v1/responses"],"expiration_date":null,"id":"openai/gpt-4","is_open_weight":false,"knowledge_cutoff":null,"links":{"details":"/api/v1/models/openai/gpt-4/endpoints"},"name":"GPT-4","per_request_limits":null,"pricing":{"completion":"0.00006","image":"0","prompt":"0.00003","request":"0"},"pricing_entries":[{"billable":"input_text","cost_usd":0.00003,"unit":"token"},{"billable":"output_text","cost_usd":0.00006,"unit":"token"}],"supported_parameters":["temperature","top_p","max_tokens"],"supported_voices":null,"top_provider":{"context_length":8192,"is_moderated":true,"max_completion_tokens":4096}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.Model? Model { get; init; }
#else
        public global::OpenRouter.Model? Model { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Model))]
#endif
        public bool IsModel => Model != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModel(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.Model? value)
        {
            value = Model;
            return IsModel;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.Model PickModel() => Model is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Model' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.EmbeddingsModelVariant2? EmbeddingsModelVariant2 { get; init; }
#else
        public global::OpenRouter.EmbeddingsModelVariant2? EmbeddingsModelVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EmbeddingsModelVariant2))]
#endif
        public bool IsEmbeddingsModelVariant2 => EmbeddingsModelVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEmbeddingsModelVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.EmbeddingsModelVariant2? value)
        {
            value = EmbeddingsModelVariant2;
            return IsEmbeddingsModelVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.EmbeddingsModelVariant2 PickEmbeddingsModelVariant2() => EmbeddingsModelVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EmbeddingsModelVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator EmbeddingsModel(global::OpenRouter.Model value) => new EmbeddingsModel((global::OpenRouter.Model?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.Model?(EmbeddingsModel @this) => @this.Model;

        /// <summary>
        ///
        /// </summary>
        public EmbeddingsModel(global::OpenRouter.Model? value)
        {
            Model = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EmbeddingsModel FromModel(global::OpenRouter.Model? value) => new EmbeddingsModel(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EmbeddingsModel(global::OpenRouter.EmbeddingsModelVariant2 value) => new EmbeddingsModel((global::OpenRouter.EmbeddingsModelVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.EmbeddingsModelVariant2?(EmbeddingsModel @this) => @this.EmbeddingsModelVariant2;

        /// <summary>
        ///
        /// </summary>
        public EmbeddingsModel(global::OpenRouter.EmbeddingsModelVariant2? value)
        {
            EmbeddingsModelVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EmbeddingsModel FromEmbeddingsModelVariant2(global::OpenRouter.EmbeddingsModelVariant2? value) => new EmbeddingsModel(value);

        /// <summary>
        ///
        /// </summary>
        public EmbeddingsModel(
            global::OpenRouter.Model? model,
            global::OpenRouter.EmbeddingsModelVariant2? embeddingsModelVariant2
            )
        {
            Model = model;
            EmbeddingsModelVariant2 = embeddingsModelVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            EmbeddingsModelVariant2 as object ??
            Model as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Model?.ToString() ??
            EmbeddingsModelVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsModel && IsEmbeddingsModelVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.Model, TResult>? model = null,
            global::System.Func<global::OpenRouter.EmbeddingsModelVariant2, TResult>? embeddingsModelVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Model is { } __value0 && model != null)
            {
                return model(__value0);
            }
            else if (EmbeddingsModelVariant2 is { } __value1 && embeddingsModelVariant2 != null)
            {
                return embeddingsModelVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.Model>? model = null,

            global::System.Action<global::OpenRouter.EmbeddingsModelVariant2>? embeddingsModelVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Model is { } __value0)
            {
                model?.Invoke(__value0);
            }
            else if (EmbeddingsModelVariant2 is { } __value1)
            {
                embeddingsModelVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.Model>? model = null,
            global::System.Action<global::OpenRouter.EmbeddingsModelVariant2>? embeddingsModelVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Model is { } __value0)
            {
                model?.Invoke(__value0);
            }
            else if (EmbeddingsModelVariant2 is { } __value1)
            {
                embeddingsModelVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Model,
                typeof(global::OpenRouter.Model),
                EmbeddingsModelVariant2,
                typeof(global::OpenRouter.EmbeddingsModelVariant2),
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
        public bool Equals(EmbeddingsModel other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.Model?>.Default.Equals(Model, other.Model) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.EmbeddingsModelVariant2?>.Default.Equals(EmbeddingsModelVariant2, other.EmbeddingsModelVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(EmbeddingsModel obj1, EmbeddingsModel obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<EmbeddingsModel>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(EmbeddingsModel obj1, EmbeddingsModel obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is EmbeddingsModel o && Equals(o);
        }
    }
}
