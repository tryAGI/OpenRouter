#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PrivateEndpointListItem : global::System.IEquatable<PrivateEndpointListItem>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.PrivateEndpointSummary? Summary { get; init; }
#else
        public global::OpenRouter.PrivateEndpointSummary? Summary { get; }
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
            out global::OpenRouter.PrivateEndpointSummary? value)
        {
            value = Summary;
            return IsSummary;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.PrivateEndpointSummary PickSummary() => Summary is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Summary' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.PrivateEndpointListItemVariant2? PrivateEndpointListItemVariant2 { get; init; }
#else
        public global::OpenRouter.PrivateEndpointListItemVariant2? PrivateEndpointListItemVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PrivateEndpointListItemVariant2))]
#endif
        public bool IsPrivateEndpointListItemVariant2 => PrivateEndpointListItemVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPrivateEndpointListItemVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.PrivateEndpointListItemVariant2? value)
        {
            value = PrivateEndpointListItemVariant2;
            return IsPrivateEndpointListItemVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.PrivateEndpointListItemVariant2 PickPrivateEndpointListItemVariant2() => PrivateEndpointListItemVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PrivateEndpointListItemVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PrivateEndpointListItem(global::OpenRouter.PrivateEndpointSummary value) => new PrivateEndpointListItem((global::OpenRouter.PrivateEndpointSummary?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.PrivateEndpointSummary?(PrivateEndpointListItem @this) => @this.Summary;

        /// <summary>
        ///
        /// </summary>
        public PrivateEndpointListItem(global::OpenRouter.PrivateEndpointSummary? value)
        {
            Summary = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PrivateEndpointListItem FromSummary(global::OpenRouter.PrivateEndpointSummary? value) => new PrivateEndpointListItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PrivateEndpointListItem(global::OpenRouter.PrivateEndpointListItemVariant2 value) => new PrivateEndpointListItem((global::OpenRouter.PrivateEndpointListItemVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.PrivateEndpointListItemVariant2?(PrivateEndpointListItem @this) => @this.PrivateEndpointListItemVariant2;

        /// <summary>
        ///
        /// </summary>
        public PrivateEndpointListItem(global::OpenRouter.PrivateEndpointListItemVariant2? value)
        {
            PrivateEndpointListItemVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PrivateEndpointListItem FromPrivateEndpointListItemVariant2(global::OpenRouter.PrivateEndpointListItemVariant2? value) => new PrivateEndpointListItem(value);

        /// <summary>
        ///
        /// </summary>
        public PrivateEndpointListItem(
            global::OpenRouter.PrivateEndpointSummary? summary,
            global::OpenRouter.PrivateEndpointListItemVariant2? privateEndpointListItemVariant2
            )
        {
            Summary = summary;
            PrivateEndpointListItemVariant2 = privateEndpointListItemVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            PrivateEndpointListItemVariant2 as object ??
            Summary as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Summary?.ToString() ??
            PrivateEndpointListItemVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSummary && IsPrivateEndpointListItemVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.PrivateEndpointSummary, TResult>? summary = null,
            global::System.Func<global::OpenRouter.PrivateEndpointListItemVariant2, TResult>? privateEndpointListItemVariant2 = null,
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
            else if (PrivateEndpointListItemVariant2 is { } __value1 && privateEndpointListItemVariant2 != null)
            {
                return privateEndpointListItemVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.PrivateEndpointSummary>? summary = null,

            global::System.Action<global::OpenRouter.PrivateEndpointListItemVariant2>? privateEndpointListItemVariant2 = null,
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
            else if (PrivateEndpointListItemVariant2 is { } __value1)
            {
                privateEndpointListItemVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.PrivateEndpointSummary>? summary = null,
            global::System.Action<global::OpenRouter.PrivateEndpointListItemVariant2>? privateEndpointListItemVariant2 = null,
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
            else if (PrivateEndpointListItemVariant2 is { } __value1)
            {
                privateEndpointListItemVariant2?.Invoke(__value1);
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
                typeof(global::OpenRouter.PrivateEndpointSummary),
                PrivateEndpointListItemVariant2,
                typeof(global::OpenRouter.PrivateEndpointListItemVariant2),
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
        public bool Equals(PrivateEndpointListItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.PrivateEndpointSummary?>.Default.Equals(Summary, other.Summary) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.PrivateEndpointListItemVariant2?>.Default.Equals(PrivateEndpointListItemVariant2, other.PrivateEndpointListItemVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PrivateEndpointListItem obj1, PrivateEndpointListItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PrivateEndpointListItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PrivateEndpointListItem obj1, PrivateEndpointListItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PrivateEndpointListItem o && Equals(o);
        }
    }
}
