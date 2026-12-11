#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProviderRoutingProblem : global::System.IEquatable<ProviderRoutingProblem>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ProviderRoutingProblemVariant1? ProviderRoutingProblemVariant1 { get; init; }
#else
        public global::OpenRouter.ProviderRoutingProblemVariant1? ProviderRoutingProblemVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderRoutingProblemVariant1))]
#endif
        public bool IsProviderRoutingProblemVariant1 => ProviderRoutingProblemVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderRoutingProblemVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ProviderRoutingProblemVariant1? value)
        {
            value = ProviderRoutingProblemVariant1;
            return IsProviderRoutingProblemVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ProviderRoutingProblemVariant1 PickProviderRoutingProblemVariant1() => ProviderRoutingProblemVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderRoutingProblemVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ProviderRoutingProblemVariant2? ProviderRoutingProblemVariant2 { get; init; }
#else
        public global::OpenRouter.ProviderRoutingProblemVariant2? ProviderRoutingProblemVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderRoutingProblemVariant2))]
#endif
        public bool IsProviderRoutingProblemVariant2 => ProviderRoutingProblemVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderRoutingProblemVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ProviderRoutingProblemVariant2? value)
        {
            value = ProviderRoutingProblemVariant2;
            return IsProviderRoutingProblemVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ProviderRoutingProblemVariant2 PickProviderRoutingProblemVariant2() => ProviderRoutingProblemVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderRoutingProblemVariant2' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ProviderRoutingProblemVariant3? ProviderRoutingProblemVariant3 { get; init; }
#else
        public global::OpenRouter.ProviderRoutingProblemVariant3? ProviderRoutingProblemVariant3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderRoutingProblemVariant3))]
#endif
        public bool IsProviderRoutingProblemVariant3 => ProviderRoutingProblemVariant3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderRoutingProblemVariant3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ProviderRoutingProblemVariant3? value)
        {
            value = ProviderRoutingProblemVariant3;
            return IsProviderRoutingProblemVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ProviderRoutingProblemVariant3 PickProviderRoutingProblemVariant3() => ProviderRoutingProblemVariant3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderRoutingProblemVariant3' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ProviderRoutingProblemVariant4? ProviderRoutingProblemVariant4 { get; init; }
#else
        public global::OpenRouter.ProviderRoutingProblemVariant4? ProviderRoutingProblemVariant4 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderRoutingProblemVariant4))]
#endif
        public bool IsProviderRoutingProblemVariant4 => ProviderRoutingProblemVariant4 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderRoutingProblemVariant4(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ProviderRoutingProblemVariant4? value)
        {
            value = ProviderRoutingProblemVariant4;
            return IsProviderRoutingProblemVariant4;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ProviderRoutingProblemVariant4 PickProviderRoutingProblemVariant4() => ProviderRoutingProblemVariant4 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderRoutingProblemVariant4' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ProviderRoutingProblemVariant5? ProviderRoutingProblemVariant5 { get; init; }
#else
        public global::OpenRouter.ProviderRoutingProblemVariant5? ProviderRoutingProblemVariant5 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderRoutingProblemVariant5))]
#endif
        public bool IsProviderRoutingProblemVariant5 => ProviderRoutingProblemVariant5 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderRoutingProblemVariant5(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ProviderRoutingProblemVariant5? value)
        {
            value = ProviderRoutingProblemVariant5;
            return IsProviderRoutingProblemVariant5;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ProviderRoutingProblemVariant5 PickProviderRoutingProblemVariant5() => ProviderRoutingProblemVariant5 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderRoutingProblemVariant5' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant1 value) => new ProviderRoutingProblem((global::OpenRouter.ProviderRoutingProblemVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ProviderRoutingProblemVariant1?(ProviderRoutingProblem @this) => @this.ProviderRoutingProblemVariant1;

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant1? value)
        {
            ProviderRoutingProblemVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingProblem FromProviderRoutingProblemVariant1(global::OpenRouter.ProviderRoutingProblemVariant1? value) => new ProviderRoutingProblem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant2 value) => new ProviderRoutingProblem((global::OpenRouter.ProviderRoutingProblemVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ProviderRoutingProblemVariant2?(ProviderRoutingProblem @this) => @this.ProviderRoutingProblemVariant2;

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant2? value)
        {
            ProviderRoutingProblemVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingProblem FromProviderRoutingProblemVariant2(global::OpenRouter.ProviderRoutingProblemVariant2? value) => new ProviderRoutingProblem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant3 value) => new ProviderRoutingProblem((global::OpenRouter.ProviderRoutingProblemVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ProviderRoutingProblemVariant3?(ProviderRoutingProblem @this) => @this.ProviderRoutingProblemVariant3;

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant3? value)
        {
            ProviderRoutingProblemVariant3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingProblem FromProviderRoutingProblemVariant3(global::OpenRouter.ProviderRoutingProblemVariant3? value) => new ProviderRoutingProblem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant4 value) => new ProviderRoutingProblem((global::OpenRouter.ProviderRoutingProblemVariant4?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ProviderRoutingProblemVariant4?(ProviderRoutingProblem @this) => @this.ProviderRoutingProblemVariant4;

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant4? value)
        {
            ProviderRoutingProblemVariant4 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingProblem FromProviderRoutingProblemVariant4(global::OpenRouter.ProviderRoutingProblemVariant4? value) => new ProviderRoutingProblem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant5 value) => new ProviderRoutingProblem((global::OpenRouter.ProviderRoutingProblemVariant5?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ProviderRoutingProblemVariant5?(ProviderRoutingProblem @this) => @this.ProviderRoutingProblemVariant5;

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingProblem(global::OpenRouter.ProviderRoutingProblemVariant5? value)
        {
            ProviderRoutingProblemVariant5 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderRoutingProblem FromProviderRoutingProblemVariant5(global::OpenRouter.ProviderRoutingProblemVariant5? value) => new ProviderRoutingProblem(value);

        /// <summary>
        ///
        /// </summary>
        public ProviderRoutingProblem(
            global::OpenRouter.ProviderRoutingProblemVariant1? providerRoutingProblemVariant1,
            global::OpenRouter.ProviderRoutingProblemVariant2? providerRoutingProblemVariant2,
            global::OpenRouter.ProviderRoutingProblemVariant3? providerRoutingProblemVariant3,
            global::OpenRouter.ProviderRoutingProblemVariant4? providerRoutingProblemVariant4,
            global::OpenRouter.ProviderRoutingProblemVariant5? providerRoutingProblemVariant5
            )
        {
            ProviderRoutingProblemVariant1 = providerRoutingProblemVariant1;
            ProviderRoutingProblemVariant2 = providerRoutingProblemVariant2;
            ProviderRoutingProblemVariant3 = providerRoutingProblemVariant3;
            ProviderRoutingProblemVariant4 = providerRoutingProblemVariant4;
            ProviderRoutingProblemVariant5 = providerRoutingProblemVariant5;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ProviderRoutingProblemVariant5 as object ??
            ProviderRoutingProblemVariant4 as object ??
            ProviderRoutingProblemVariant3 as object ??
            ProviderRoutingProblemVariant2 as object ??
            ProviderRoutingProblemVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ProviderRoutingProblemVariant1?.ToString() ??
            ProviderRoutingProblemVariant2?.ToString() ??
            ProviderRoutingProblemVariant3?.ToString() ??
            ProviderRoutingProblemVariant4?.ToString() ??
            ProviderRoutingProblemVariant5?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsProviderRoutingProblemVariant1 && !IsProviderRoutingProblemVariant2 && !IsProviderRoutingProblemVariant3 && !IsProviderRoutingProblemVariant4 && !IsProviderRoutingProblemVariant5 || !IsProviderRoutingProblemVariant1 && IsProviderRoutingProblemVariant2 && !IsProviderRoutingProblemVariant3 && !IsProviderRoutingProblemVariant4 && !IsProviderRoutingProblemVariant5 || !IsProviderRoutingProblemVariant1 && !IsProviderRoutingProblemVariant2 && IsProviderRoutingProblemVariant3 && !IsProviderRoutingProblemVariant4 && !IsProviderRoutingProblemVariant5 || !IsProviderRoutingProblemVariant1 && !IsProviderRoutingProblemVariant2 && !IsProviderRoutingProblemVariant3 && IsProviderRoutingProblemVariant4 && !IsProviderRoutingProblemVariant5 || !IsProviderRoutingProblemVariant1 && !IsProviderRoutingProblemVariant2 && !IsProviderRoutingProblemVariant3 && !IsProviderRoutingProblemVariant4 && IsProviderRoutingProblemVariant5;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.ProviderRoutingProblemVariant1, TResult>? providerRoutingProblemVariant1 = null,
            global::System.Func<global::OpenRouter.ProviderRoutingProblemVariant2, TResult>? providerRoutingProblemVariant2 = null,
            global::System.Func<global::OpenRouter.ProviderRoutingProblemVariant3, TResult>? providerRoutingProblemVariant3 = null,
            global::System.Func<global::OpenRouter.ProviderRoutingProblemVariant4, TResult>? providerRoutingProblemVariant4 = null,
            global::System.Func<global::OpenRouter.ProviderRoutingProblemVariant5, TResult>? providerRoutingProblemVariant5 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ProviderRoutingProblemVariant1 is { } __value0 && providerRoutingProblemVariant1 != null)
            {
                return providerRoutingProblemVariant1(__value0);
            }
            else if (ProviderRoutingProblemVariant2 is { } __value1 && providerRoutingProblemVariant2 != null)
            {
                return providerRoutingProblemVariant2(__value1);
            }
            else if (ProviderRoutingProblemVariant3 is { } __value2 && providerRoutingProblemVariant3 != null)
            {
                return providerRoutingProblemVariant3(__value2);
            }
            else if (ProviderRoutingProblemVariant4 is { } __value3 && providerRoutingProblemVariant4 != null)
            {
                return providerRoutingProblemVariant4(__value3);
            }
            else if (ProviderRoutingProblemVariant5 is { } __value4 && providerRoutingProblemVariant5 != null)
            {
                return providerRoutingProblemVariant5(__value4);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant1>? providerRoutingProblemVariant1 = null,

            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant2>? providerRoutingProblemVariant2 = null,

            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant3>? providerRoutingProblemVariant3 = null,

            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant4>? providerRoutingProblemVariant4 = null,

            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant5>? providerRoutingProblemVariant5 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ProviderRoutingProblemVariant1 is { } __value0)
            {
                providerRoutingProblemVariant1?.Invoke(__value0);
            }
            else if (ProviderRoutingProblemVariant2 is { } __value1)
            {
                providerRoutingProblemVariant2?.Invoke(__value1);
            }
            else if (ProviderRoutingProblemVariant3 is { } __value2)
            {
                providerRoutingProblemVariant3?.Invoke(__value2);
            }
            else if (ProviderRoutingProblemVariant4 is { } __value3)
            {
                providerRoutingProblemVariant4?.Invoke(__value3);
            }
            else if (ProviderRoutingProblemVariant5 is { } __value4)
            {
                providerRoutingProblemVariant5?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant1>? providerRoutingProblemVariant1 = null,
            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant2>? providerRoutingProblemVariant2 = null,
            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant3>? providerRoutingProblemVariant3 = null,
            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant4>? providerRoutingProblemVariant4 = null,
            global::System.Action<global::OpenRouter.ProviderRoutingProblemVariant5>? providerRoutingProblemVariant5 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ProviderRoutingProblemVariant1 is { } __value0)
            {
                providerRoutingProblemVariant1?.Invoke(__value0);
            }
            else if (ProviderRoutingProblemVariant2 is { } __value1)
            {
                providerRoutingProblemVariant2?.Invoke(__value1);
            }
            else if (ProviderRoutingProblemVariant3 is { } __value2)
            {
                providerRoutingProblemVariant3?.Invoke(__value2);
            }
            else if (ProviderRoutingProblemVariant4 is { } __value3)
            {
                providerRoutingProblemVariant4?.Invoke(__value3);
            }
            else if (ProviderRoutingProblemVariant5 is { } __value4)
            {
                providerRoutingProblemVariant5?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ProviderRoutingProblemVariant1,
                typeof(global::OpenRouter.ProviderRoutingProblemVariant1),
                ProviderRoutingProblemVariant2,
                typeof(global::OpenRouter.ProviderRoutingProblemVariant2),
                ProviderRoutingProblemVariant3,
                typeof(global::OpenRouter.ProviderRoutingProblemVariant3),
                ProviderRoutingProblemVariant4,
                typeof(global::OpenRouter.ProviderRoutingProblemVariant4),
                ProviderRoutingProblemVariant5,
                typeof(global::OpenRouter.ProviderRoutingProblemVariant5),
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
        public bool Equals(ProviderRoutingProblem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ProviderRoutingProblemVariant1?>.Default.Equals(ProviderRoutingProblemVariant1, other.ProviderRoutingProblemVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ProviderRoutingProblemVariant2?>.Default.Equals(ProviderRoutingProblemVariant2, other.ProviderRoutingProblemVariant2) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ProviderRoutingProblemVariant3?>.Default.Equals(ProviderRoutingProblemVariant3, other.ProviderRoutingProblemVariant3) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ProviderRoutingProblemVariant4?>.Default.Equals(ProviderRoutingProblemVariant4, other.ProviderRoutingProblemVariant4) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ProviderRoutingProblemVariant5?>.Default.Equals(ProviderRoutingProblemVariant5, other.ProviderRoutingProblemVariant5)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ProviderRoutingProblem obj1, ProviderRoutingProblem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ProviderRoutingProblem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProviderRoutingProblem obj1, ProviderRoutingProblem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProviderRoutingProblem o && Equals(o);
        }
    }
}
