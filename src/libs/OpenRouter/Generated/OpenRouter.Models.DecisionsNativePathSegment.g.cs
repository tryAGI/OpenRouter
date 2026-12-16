#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct DecisionsNativePathSegment : global::System.IEquatable<DecisionsNativePathSegment>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? DecisionsNativePathSegmentVariant1 { get; init; }
#else
        public string? DecisionsNativePathSegmentVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DecisionsNativePathSegmentVariant1))]
#endif
        public bool IsDecisionsNativePathSegmentVariant1 => DecisionsNativePathSegmentVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDecisionsNativePathSegmentVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = DecisionsNativePathSegmentVariant1;
            return IsDecisionsNativePathSegmentVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickDecisionsNativePathSegmentVariant1() => DecisionsNativePathSegmentVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DecisionsNativePathSegmentVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public int? DecisionsNativePathSegmentVariant2 { get; init; }
#else
        public int? DecisionsNativePathSegmentVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DecisionsNativePathSegmentVariant2))]
#endif
        public bool IsDecisionsNativePathSegmentVariant2 => DecisionsNativePathSegmentVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDecisionsNativePathSegmentVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out int? value)
        {
            value = DecisionsNativePathSegmentVariant2;
            return IsDecisionsNativePathSegmentVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public int PickDecisionsNativePathSegmentVariant2() => DecisionsNativePathSegmentVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DecisionsNativePathSegmentVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator DecisionsNativePathSegment(string value) => new DecisionsNativePathSegment((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(DecisionsNativePathSegment @this) => @this.DecisionsNativePathSegmentVariant1;

        /// <summary>
        ///
        /// </summary>
        public DecisionsNativePathSegment(string? value)
        {
            DecisionsNativePathSegmentVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DecisionsNativePathSegment FromDecisionsNativePathSegmentVariant1(string? value) => new DecisionsNativePathSegment(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DecisionsNativePathSegment(int value) => new DecisionsNativePathSegment((int?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator int?(DecisionsNativePathSegment @this) => @this.DecisionsNativePathSegmentVariant2;

        /// <summary>
        ///
        /// </summary>
        public DecisionsNativePathSegment(int? value)
        {
            DecisionsNativePathSegmentVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DecisionsNativePathSegment FromDecisionsNativePathSegmentVariant2(int? value) => new DecisionsNativePathSegment(value);

        /// <summary>
        ///
        /// </summary>
        public DecisionsNativePathSegment(
            string? decisionsNativePathSegmentVariant1,
            int? decisionsNativePathSegmentVariant2
            )
        {
            DecisionsNativePathSegmentVariant1 = decisionsNativePathSegmentVariant1;
            DecisionsNativePathSegmentVariant2 = decisionsNativePathSegmentVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            DecisionsNativePathSegmentVariant2 as object ??
            DecisionsNativePathSegmentVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            DecisionsNativePathSegmentVariant1?.ToString() ??
            DecisionsNativePathSegmentVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsDecisionsNativePathSegmentVariant1 || IsDecisionsNativePathSegmentVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<string, TResult>? decisionsNativePathSegmentVariant1 = null,
            global::System.Func<int?, TResult>? decisionsNativePathSegmentVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (DecisionsNativePathSegmentVariant1 is { } __value0 && decisionsNativePathSegmentVariant1 != null)
            {
                return decisionsNativePathSegmentVariant1(__value0);
            }
            else if (DecisionsNativePathSegmentVariant2 is { } __value1 && decisionsNativePathSegmentVariant2 != null)
            {
                return decisionsNativePathSegmentVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<string>? decisionsNativePathSegmentVariant1 = null,

            global::System.Action<int?>? decisionsNativePathSegmentVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (DecisionsNativePathSegmentVariant1 is { } __value0)
            {
                decisionsNativePathSegmentVariant1?.Invoke(__value0);
            }
            else if (DecisionsNativePathSegmentVariant2 is { } __value1)
            {
                decisionsNativePathSegmentVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<string>? decisionsNativePathSegmentVariant1 = null,
            global::System.Action<int?>? decisionsNativePathSegmentVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (DecisionsNativePathSegmentVariant1 is { } __value0)
            {
                decisionsNativePathSegmentVariant1?.Invoke(__value0);
            }
            else if (DecisionsNativePathSegmentVariant2 is { } __value1)
            {
                decisionsNativePathSegmentVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                DecisionsNativePathSegmentVariant1,
                typeof(string),
                DecisionsNativePathSegmentVariant2,
                typeof(int),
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
        public bool Equals(DecisionsNativePathSegment other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(DecisionsNativePathSegmentVariant1, other.DecisionsNativePathSegmentVariant1) &&
                global::System.Collections.Generic.EqualityComparer<int?>.Default.Equals(DecisionsNativePathSegmentVariant2, other.DecisionsNativePathSegmentVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(DecisionsNativePathSegment obj1, DecisionsNativePathSegment obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<DecisionsNativePathSegment>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(DecisionsNativePathSegment obj1, DecisionsNativePathSegment obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is DecisionsNativePathSegment o && Equals(o);
        }
    }
}
