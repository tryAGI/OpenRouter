#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Either `"all"` to cover every model or a non-empty list of exact model slugs.<br/>
    /// Example: all
    /// </summary>
    public readonly partial struct GuardrailCapacityLimitModels : global::System.IEquatable<GuardrailCapacityLimitModels>
    {
        /// <summary>
        /// Apply this limit to every model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ModelsEnum? Enum { get; init; }
#else
        public global::OpenRouter.ModelsEnum? Enum { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Enum))]
#endif
        public bool IsEnum => Enum != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnum(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ModelsEnum? value)
        {
            value = Enum;
            return IsEnum;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ModelsEnum PickEnum() => Enum is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enum' but the value was {ToString()}.");

        /// <summary>
        /// Exact model slugs covered by this limit (wildcards are not supported).<br/>
        /// Example: [openai/gpt-4o]
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<string>? GuardrailCapacityLimitModelsVariant2 { get; init; }
#else
        public global::System.Collections.Generic.IList<string>? GuardrailCapacityLimitModelsVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GuardrailCapacityLimitModelsVariant2))]
#endif
        public bool IsGuardrailCapacityLimitModelsVariant2 => GuardrailCapacityLimitModelsVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGuardrailCapacityLimitModelsVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<string>? value)
        {
            value = GuardrailCapacityLimitModelsVariant2;
            return IsGuardrailCapacityLimitModelsVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string> PickGuardrailCapacityLimitModelsVariant2() => GuardrailCapacityLimitModelsVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GuardrailCapacityLimitModelsVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator GuardrailCapacityLimitModels(global::OpenRouter.ModelsEnum value) => new GuardrailCapacityLimitModels((global::OpenRouter.ModelsEnum?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ModelsEnum?(GuardrailCapacityLimitModels @this) => @this.Enum;

        /// <summary>
        ///
        /// </summary>
        public GuardrailCapacityLimitModels(global::OpenRouter.ModelsEnum? value)
        {
            Enum = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static GuardrailCapacityLimitModels FromEnum(global::OpenRouter.ModelsEnum? value) => new GuardrailCapacityLimitModels(value);

        /// <summary>
        ///
        /// </summary>
        public GuardrailCapacityLimitModels(
            global::OpenRouter.ModelsEnum? @enum,
            global::System.Collections.Generic.IList<string>? guardrailCapacityLimitModelsVariant2
            )
        {
            Enum = @enum;
            GuardrailCapacityLimitModelsVariant2 = guardrailCapacityLimitModelsVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            GuardrailCapacityLimitModelsVariant2 as object ??
            Enum as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Enum?.ToValueString() ??
            GuardrailCapacityLimitModelsVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEnum || IsGuardrailCapacityLimitModelsVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.ModelsEnum?, TResult>? @enum = null,
            global::System.Func<global::System.Collections.Generic.IList<string>, TResult>? guardrailCapacityLimitModelsVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enum is { } __value0 && @enum != null)
            {
                return @enum(__value0);
            }
            else if (GuardrailCapacityLimitModelsVariant2 is { } __value1 && guardrailCapacityLimitModelsVariant2 != null)
            {
                return guardrailCapacityLimitModelsVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.ModelsEnum?>? @enum = null,

            global::System.Action<global::System.Collections.Generic.IList<string>>? guardrailCapacityLimitModelsVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enum is { } __value0)
            {
                @enum?.Invoke(__value0);
            }
            else if (GuardrailCapacityLimitModelsVariant2 is { } __value1)
            {
                guardrailCapacityLimitModelsVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.ModelsEnum?>? @enum = null,
            global::System.Action<global::System.Collections.Generic.IList<string>>? guardrailCapacityLimitModelsVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enum is { } __value0)
            {
                @enum?.Invoke(__value0);
            }
            else if (GuardrailCapacityLimitModelsVariant2 is { } __value1)
            {
                guardrailCapacityLimitModelsVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Enum,
                typeof(global::OpenRouter.ModelsEnum),
                GuardrailCapacityLimitModelsVariant2,
                typeof(global::System.Collections.Generic.IList<string>),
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
        public bool Equals(GuardrailCapacityLimitModels other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ModelsEnum?>.Default.Equals(Enum, other.Enum) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<string>?>.Default.Equals(GuardrailCapacityLimitModelsVariant2, other.GuardrailCapacityLimitModelsVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(GuardrailCapacityLimitModels obj1, GuardrailCapacityLimitModels obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<GuardrailCapacityLimitModels>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(GuardrailCapacityLimitModels obj1, GuardrailCapacityLimitModels obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is GuardrailCapacityLimitModels o && Equals(o);
        }
    }
}
