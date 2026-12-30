#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Information about an AI model available on OpenRouter<br/>
    /// Example: {"architecture":{"input_modalities":["text"],"instruct_type":"chatml","modality":"text-\u003Etext","output_modalities":["text"],"tokenizer":"GPT"},"canonical_slug":"openai/gpt-4","context_length":8192,"created":1692901234,"default_parameters":null,"description":"GPT-4 is a large multimodal model that can solve difficult problems with greater accuracy.","endpoints":["/api/v1/chat/completions","/api/v1/completions","/api/v1/messages","/api/v1/responses"],"expiration_date":null,"id":"openai/gpt-4","is_open_weight":false,"knowledge_cutoff":null,"links":{"details":"/api/v1/models/openai/gpt-4/endpoints"},"name":"GPT-4","per_request_limits":null,"pricing":{"completion":"0.00006","image":"0","prompt":"0.00003","request":"0"},"pricing_entries":[{"billable":"input_text","cost_usd":0.00003,"unit":"token"},{"billable":"output_text","cost_usd":0.00006,"unit":"token"}],"supported_parameters":["temperature","top_p","max_tokens"],"supported_voices":null,"top_provider":{"context_length":8192,"is_moderated":true,"max_completion_tokens":4096}}
    /// </summary>
    public readonly partial struct RerankModel : global::System.IEquatable<RerankModel>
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
        public global::OpenRouter.RerankModelVariant2? RerankModelVariant2 { get; init; }
#else
        public global::OpenRouter.RerankModelVariant2? RerankModelVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RerankModelVariant2))]
#endif
        public bool IsRerankModelVariant2 => RerankModelVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRerankModelVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.RerankModelVariant2? value)
        {
            value = RerankModelVariant2;
            return IsRerankModelVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.RerankModelVariant2 PickRerankModelVariant2() => RerankModelVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RerankModelVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator RerankModel(global::OpenRouter.Model value) => new RerankModel((global::OpenRouter.Model?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.Model?(RerankModel @this) => @this.Model;

        /// <summary>
        ///
        /// </summary>
        public RerankModel(global::OpenRouter.Model? value)
        {
            Model = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static RerankModel FromModel(global::OpenRouter.Model? value) => new RerankModel(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator RerankModel(global::OpenRouter.RerankModelVariant2 value) => new RerankModel((global::OpenRouter.RerankModelVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.RerankModelVariant2?(RerankModel @this) => @this.RerankModelVariant2;

        /// <summary>
        ///
        /// </summary>
        public RerankModel(global::OpenRouter.RerankModelVariant2? value)
        {
            RerankModelVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static RerankModel FromRerankModelVariant2(global::OpenRouter.RerankModelVariant2? value) => new RerankModel(value);

        /// <summary>
        ///
        /// </summary>
        public RerankModel(
            global::OpenRouter.Model? model,
            global::OpenRouter.RerankModelVariant2? rerankModelVariant2
            )
        {
            Model = model;
            RerankModelVariant2 = rerankModelVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            RerankModelVariant2 as object ??
            Model as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Model?.ToString() ??
            RerankModelVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsModel && IsRerankModelVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.Model, TResult>? model = null,
            global::System.Func<global::OpenRouter.RerankModelVariant2, TResult>? rerankModelVariant2 = null,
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
            else if (RerankModelVariant2 is { } __value1 && rerankModelVariant2 != null)
            {
                return rerankModelVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.Model>? model = null,

            global::System.Action<global::OpenRouter.RerankModelVariant2>? rerankModelVariant2 = null,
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
            else if (RerankModelVariant2 is { } __value1)
            {
                rerankModelVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.Model>? model = null,
            global::System.Action<global::OpenRouter.RerankModelVariant2>? rerankModelVariant2 = null,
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
            else if (RerankModelVariant2 is { } __value1)
            {
                rerankModelVariant2?.Invoke(__value1);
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
                RerankModelVariant2,
                typeof(global::OpenRouter.RerankModelVariant2),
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
        public bool Equals(RerankModel other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.Model?>.Default.Equals(Model, other.Model) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.RerankModelVariant2?>.Default.Equals(RerankModelVariant2, other.RerankModelVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(RerankModel obj1, RerankModel obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<RerankModel>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(RerankModel obj1, RerankModel obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is RerankModel o && Equals(o);
        }
    }
}
