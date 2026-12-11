#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProviderRoutingConfig : global::System.IEquatable<ProviderRoutingConfig>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ProviderRoutingConfigSummary? Summary { get; init; }
#else
        public global::OpenRouter.ProviderRoutingConfigSummary? Summary { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Summary))]
#endif
        public bool IsSummary => Summary != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSummary(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ProviderRoutingConfigSummary? value)
        {
            value = Summary;
            return IsSummary;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ProviderRoutingConfigSummary PickSummary() => Summary is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Summary' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ProviderRoutingConfigVariant2? ProviderRoutingConfigVariant2 { get; init; }
#else
        public global::OpenRouter.ProviderRoutingConfigVariant2? ProviderRoutingConfigVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderRoutingConfigVariant2))]
#endif
        public bool IsProviderRoutingConfigVariant2 => ProviderRoutingConfigVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderRoutingConfigVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ProviderRoutingConfigVariant2? value)
        {
            value = ProviderRoutingConfigVariant2;
            return IsProviderRoutingConfigVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ProviderRoutingConfigVariant2 PickProviderRoutingConfigVariant2() => ProviderRoutingConfigVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderRoutingConfigVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderRoutingConfig(global::OpenRouter.ProviderRoutingConfigSummary value) => new ProviderRoutingConfig((global::OpenRouter.ProviderRoutingConfigSummary?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ProviderRoutingConfigSummary?(ProviderRoutingConfig @this) => @this.Summary;

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingConfig(global::OpenRouter.ProviderRoutingConfigSummary? value)
        {
            Summary = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfig FromSummary(global::OpenRouter.ProviderRoutingConfigSummary? value) => new ProviderRoutingConfig(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderRoutingConfig(global::OpenRouter.ProviderRoutingConfigVariant2 value) => new ProviderRoutingConfig((global::OpenRouter.ProviderRoutingConfigVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ProviderRoutingConfigVariant2?(ProviderRoutingConfig @this) => @this.ProviderRoutingConfigVariant2;

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingConfig(global::OpenRouter.ProviderRoutingConfigVariant2? value)
        {
            ProviderRoutingConfigVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingConfig FromProviderRoutingConfigVariant2(global::OpenRouter.ProviderRoutingConfigVariant2? value) => new ProviderRoutingConfig(value);

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingConfig(
            global::OpenRouter.ProviderRoutingConfigSummary? summary,
            global::OpenRouter.ProviderRoutingConfigVariant2? providerRoutingConfigVariant2
            )
        {
            Summary = summary;
            ProviderRoutingConfigVariant2 = providerRoutingConfigVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ProviderRoutingConfigVariant2 as object ??
            Summary as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Summary?.ToString() ??
            ProviderRoutingConfigVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSummary && IsProviderRoutingConfigVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.ProviderRoutingConfigSummary, TResult>? summary = null,
            global::System.Func<global::OpenRouter.ProviderRoutingConfigVariant2, TResult>? providerRoutingConfigVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Summary is { } __value0 && summary != null)
            {
                return summary(__value0);
            }
            else if (ProviderRoutingConfigVariant2 is { } __value1 && providerRoutingConfigVariant2 != null)
            {
                return providerRoutingConfigVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.ProviderRoutingConfigSummary>? summary = null,

            global::System.Action<global::OpenRouter.ProviderRoutingConfigVariant2>? providerRoutingConfigVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Summary is { } __value0)
            {
                summary?.Invoke(__value0);
            }
            else if (ProviderRoutingConfigVariant2 is { } __value1)
            {
                providerRoutingConfigVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.ProviderRoutingConfigSummary>? summary = null,
            global::System.Action<global::OpenRouter.ProviderRoutingConfigVariant2>? providerRoutingConfigVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Summary is { } __value0)
            {
                summary?.Invoke(__value0);
            }
            else if (ProviderRoutingConfigVariant2 is { } __value1)
            {
                providerRoutingConfigVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Summary,
                typeof(global::OpenRouter.ProviderRoutingConfigSummary),
                ProviderRoutingConfigVariant2,
                typeof(global::OpenRouter.ProviderRoutingConfigVariant2),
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
        public bool Equals(ProviderRoutingConfig other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ProviderRoutingConfigSummary?>.Default.Equals(Summary, other.Summary) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ProviderRoutingConfigVariant2?>.Default.Equals(ProviderRoutingConfigVariant2, other.ProviderRoutingConfigVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ProviderRoutingConfig obj1, ProviderRoutingConfig obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ProviderRoutingConfig>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProviderRoutingConfig obj1, ProviderRoutingConfig obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProviderRoutingConfig o && Equals(o);
        }
    }
}
