#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProviderRoutingListRef : global::System.IEquatable<ProviderRoutingListRef>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ProviderRoutingListRefVariant1? ProviderRoutingListRefVariant1 { get; init; }
#else
        public global::OpenRouter.ProviderRoutingListRefVariant1? ProviderRoutingListRefVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderRoutingListRefVariant1))]
#endif
        public bool IsProviderRoutingListRefVariant1 => ProviderRoutingListRefVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderRoutingListRefVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ProviderRoutingListRefVariant1? value)
        {
            value = ProviderRoutingListRefVariant1;
            return IsProviderRoutingListRefVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ProviderRoutingListRefVariant1 PickProviderRoutingListRefVariant1() => ProviderRoutingListRefVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderRoutingListRefVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ProviderRoutingListRefVariant2? ProviderRoutingListRefVariant2 { get; init; }
#else
        public global::OpenRouter.ProviderRoutingListRefVariant2? ProviderRoutingListRefVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderRoutingListRefVariant2))]
#endif
        public bool IsProviderRoutingListRefVariant2 => ProviderRoutingListRefVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderRoutingListRefVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ProviderRoutingListRefVariant2? value)
        {
            value = ProviderRoutingListRefVariant2;
            return IsProviderRoutingListRefVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ProviderRoutingListRefVariant2 PickProviderRoutingListRefVariant2() => ProviderRoutingListRefVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderRoutingListRefVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderRoutingListRef(global::OpenRouter.ProviderRoutingListRefVariant1 value) => new ProviderRoutingListRef((global::OpenRouter.ProviderRoutingListRefVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ProviderRoutingListRefVariant1?(ProviderRoutingListRef @this) => @this.ProviderRoutingListRefVariant1;

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingListRef(global::OpenRouter.ProviderRoutingListRefVariant1? value)
        {
            ProviderRoutingListRefVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingListRef FromProviderRoutingListRefVariant1(global::OpenRouter.ProviderRoutingListRefVariant1? value) => new ProviderRoutingListRef(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderRoutingListRef(global::OpenRouter.ProviderRoutingListRefVariant2 value) => new ProviderRoutingListRef((global::OpenRouter.ProviderRoutingListRefVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ProviderRoutingListRefVariant2?(ProviderRoutingListRef @this) => @this.ProviderRoutingListRefVariant2;

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingListRef(global::OpenRouter.ProviderRoutingListRefVariant2? value)
        {
            ProviderRoutingListRefVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingListRef FromProviderRoutingListRefVariant2(global::OpenRouter.ProviderRoutingListRefVariant2? value) => new ProviderRoutingListRef(value);

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingListRef(
            global::OpenRouter.ProviderRoutingListRefVariant1? providerRoutingListRefVariant1,
            global::OpenRouter.ProviderRoutingListRefVariant2? providerRoutingListRefVariant2
            )
        {
            ProviderRoutingListRefVariant1 = providerRoutingListRefVariant1;
            ProviderRoutingListRefVariant2 = providerRoutingListRefVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ProviderRoutingListRefVariant2 as object ??
            ProviderRoutingListRefVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ProviderRoutingListRefVariant1?.ToString() ??
            ProviderRoutingListRefVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsProviderRoutingListRefVariant1 && !IsProviderRoutingListRefVariant2 || !IsProviderRoutingListRefVariant1 && IsProviderRoutingListRefVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.ProviderRoutingListRefVariant1, TResult>? providerRoutingListRefVariant1 = null,
            global::System.Func<global::OpenRouter.ProviderRoutingListRefVariant2, TResult>? providerRoutingListRefVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ProviderRoutingListRefVariant1 is { } __value0 && providerRoutingListRefVariant1 != null)
            {
                return providerRoutingListRefVariant1(__value0);
            }
            else if (ProviderRoutingListRefVariant2 is { } __value1 && providerRoutingListRefVariant2 != null)
            {
                return providerRoutingListRefVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.ProviderRoutingListRefVariant1>? providerRoutingListRefVariant1 = null,

            global::System.Action<global::OpenRouter.ProviderRoutingListRefVariant2>? providerRoutingListRefVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ProviderRoutingListRefVariant1 is { } __value0)
            {
                providerRoutingListRefVariant1?.Invoke(__value0);
            }
            else if (ProviderRoutingListRefVariant2 is { } __value1)
            {
                providerRoutingListRefVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.ProviderRoutingListRefVariant1>? providerRoutingListRefVariant1 = null,
            global::System.Action<global::OpenRouter.ProviderRoutingListRefVariant2>? providerRoutingListRefVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ProviderRoutingListRefVariant1 is { } __value0)
            {
                providerRoutingListRefVariant1?.Invoke(__value0);
            }
            else if (ProviderRoutingListRefVariant2 is { } __value1)
            {
                providerRoutingListRefVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ProviderRoutingListRefVariant1,
                typeof(global::OpenRouter.ProviderRoutingListRefVariant1),
                ProviderRoutingListRefVariant2,
                typeof(global::OpenRouter.ProviderRoutingListRefVariant2),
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
        public bool Equals(ProviderRoutingListRef other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ProviderRoutingListRefVariant1?>.Default.Equals(ProviderRoutingListRefVariant1, other.ProviderRoutingListRefVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ProviderRoutingListRefVariant2?>.Default.Equals(ProviderRoutingListRefVariant2, other.ProviderRoutingListRefVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ProviderRoutingListRef obj1, ProviderRoutingListRef obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ProviderRoutingListRef>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProviderRoutingListRef obj1, ProviderRoutingListRef obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProviderRoutingListRef o && Equals(o);
        }
    }
}
