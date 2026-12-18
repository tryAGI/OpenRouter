#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A Decisions question using a boolean, choice, multiple-choice, ordered score, or image bounding-box evaluation.
    /// </summary>
    public readonly partial struct Questions : global::System.IEquatable<Questions>
    {
        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsRequestQuestionsDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsNoulQuestion? Noul { get; init; }
#else
        public global::OpenRouter.DecisionsNoulQuestion? Noul { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Noul))]
#endif
        public bool IsNoul => Noul != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNoul(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsNoulQuestion? value)
        {
            value = Noul;
            return IsNoul;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsNoulQuestion PickNoul() => Noul is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Noul' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsChoiceQuestion? Choice { get; init; }
#else
        public global::OpenRouter.DecisionsChoiceQuestion? Choice { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Choice))]
#endif
        public bool IsChoice => Choice != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChoice(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsChoiceQuestion? value)
        {
            value = Choice;
            return IsChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsChoiceQuestion PickChoice() => Choice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Choice' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsScoreQuestion? Score { get; init; }
#else
        public global::OpenRouter.DecisionsScoreQuestion? Score { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Score))]
#endif
        public bool IsScore => Score != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScore(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsScoreQuestion? value)
        {
            value = Score;
            return IsScore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsScoreQuestion PickScore() => Score is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Score' but the value was {ToString()}.");

        /// <summary>
        /// Finds one target in an image in `state` and answers with one bounding box (`top`, `bottom`, `left`, `right` as fractions of the image). Served by TypeSafe Jev endpoints only; every other provider rejects a box question with `400` before anything is sent upstream.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsBoxQuestion? Box { get; init; }
#else
        public global::OpenRouter.DecisionsBoxQuestion? Box { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Box))]
#endif
        public bool IsBox => Box != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBox(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsBoxQuestion? value)
        {
            value = Box;
            return IsBox;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsBoxQuestion PickBox() => Box is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Box' but the value was {ToString()}.");

        /// <summary>
        /// Selects every option in `criteria` that applies, possibly none, in one pass. Answered only by endpoints that serve it natively; every other endpoint rejects it with `400` before anything is sent upstream.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsMultiChoiceQuestion? MultiChoice { get; init; }
#else
        public global::OpenRouter.DecisionsMultiChoiceQuestion? MultiChoice { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MultiChoice))]
#endif
        public bool IsMultiChoice => MultiChoice != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMultiChoice(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsMultiChoiceQuestion? value)
        {
            value = MultiChoice;
            return IsMultiChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsMultiChoiceQuestion PickMultiChoice() => MultiChoice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiChoice' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions(global::OpenRouter.DecisionsNoulQuestion value) => new Questions((global::OpenRouter.DecisionsNoulQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsNoulQuestion?(Questions @this) => @this.Noul;

        /// <summary>
        ///
        /// </summary>
        public Questions(global::OpenRouter.DecisionsNoulQuestion? value)
        {
            Noul = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions FromNoul(global::OpenRouter.DecisionsNoulQuestion? value) => new Questions(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions(global::OpenRouter.DecisionsChoiceQuestion value) => new Questions((global::OpenRouter.DecisionsChoiceQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsChoiceQuestion?(Questions @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public Questions(global::OpenRouter.DecisionsChoiceQuestion? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions FromChoice(global::OpenRouter.DecisionsChoiceQuestion? value) => new Questions(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions(global::OpenRouter.DecisionsScoreQuestion value) => new Questions((global::OpenRouter.DecisionsScoreQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsScoreQuestion?(Questions @this) => @this.Score;

        /// <summary>
        ///
        /// </summary>
        public Questions(global::OpenRouter.DecisionsScoreQuestion? value)
        {
            Score = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions FromScore(global::OpenRouter.DecisionsScoreQuestion? value) => new Questions(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions(global::OpenRouter.DecisionsBoxQuestion value) => new Questions((global::OpenRouter.DecisionsBoxQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsBoxQuestion?(Questions @this) => @this.Box;

        /// <summary>
        ///
        /// </summary>
        public Questions(global::OpenRouter.DecisionsBoxQuestion? value)
        {
            Box = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions FromBox(global::OpenRouter.DecisionsBoxQuestion? value) => new Questions(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions(global::OpenRouter.DecisionsMultiChoiceQuestion value) => new Questions((global::OpenRouter.DecisionsMultiChoiceQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsMultiChoiceQuestion?(Questions @this) => @this.MultiChoice;

        /// <summary>
        ///
        /// </summary>
        public Questions(global::OpenRouter.DecisionsMultiChoiceQuestion? value)
        {
            MultiChoice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions FromMultiChoice(global::OpenRouter.DecisionsMultiChoiceQuestion? value) => new Questions(value);

        /// <summary>
        ///
        /// </summary>
        public Questions(
            global::OpenRouter.DecisionsRequestQuestionsDiscriminatorType? type,
            global::OpenRouter.DecisionsNoulQuestion? noul,
            global::OpenRouter.DecisionsChoiceQuestion? choice,
            global::OpenRouter.DecisionsScoreQuestion? score,
            global::OpenRouter.DecisionsBoxQuestion? box,
            global::OpenRouter.DecisionsMultiChoiceQuestion? multiChoice
            )
        {
            Type = type;

            Noul = noul;
            Choice = choice;
            Score = score;
            Box = box;
            MultiChoice = multiChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            MultiChoice as object ??
            Box as object ??
            Score as object ??
            Choice as object ??
            Noul as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Noul?.ToString() ??
            Choice?.ToString() ??
            Score?.ToString() ??
            Box?.ToString() ??
            MultiChoice?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice || !IsNoul && IsChoice && !IsScore && !IsBox && !IsMultiChoice || !IsNoul && !IsChoice && IsScore && !IsBox && !IsMultiChoice || !IsNoul && !IsChoice && !IsScore && IsBox && !IsMultiChoice || !IsNoul && !IsChoice && !IsScore && !IsBox && IsMultiChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.DecisionsNoulQuestion, TResult>? noul = null,
            global::System.Func<global::OpenRouter.DecisionsChoiceQuestion, TResult>? choice = null,
            global::System.Func<global::OpenRouter.DecisionsScoreQuestion, TResult>? score = null,
            global::System.Func<global::OpenRouter.DecisionsBoxQuestion, TResult>? box = null,
            global::System.Func<global::OpenRouter.DecisionsMultiChoiceQuestion, TResult>? multiChoice = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Noul is { } __value0 && noul != null)
            {
                return noul(__value0);
            }
            else if (Choice is { } __value1 && choice != null)
            {
                return choice(__value1);
            }
            else if (Score is { } __value2 && score != null)
            {
                return score(__value2);
            }
            else if (Box is { } __value3 && box != null)
            {
                return box(__value3);
            }
            else if (MultiChoice is { } __value4 && multiChoice != null)
            {
                return multiChoice(__value4);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.DecisionsNoulQuestion>? noul = null,

            global::System.Action<global::OpenRouter.DecisionsChoiceQuestion>? choice = null,

            global::System.Action<global::OpenRouter.DecisionsScoreQuestion>? score = null,

            global::System.Action<global::OpenRouter.DecisionsBoxQuestion>? box = null,

            global::System.Action<global::OpenRouter.DecisionsMultiChoiceQuestion>? multiChoice = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Noul is { } __value0)
            {
                noul?.Invoke(__value0);
            }
            else if (Choice is { } __value1)
            {
                choice?.Invoke(__value1);
            }
            else if (Score is { } __value2)
            {
                score?.Invoke(__value2);
            }
            else if (Box is { } __value3)
            {
                box?.Invoke(__value3);
            }
            else if (MultiChoice is { } __value4)
            {
                multiChoice?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.DecisionsNoulQuestion>? noul = null,
            global::System.Action<global::OpenRouter.DecisionsChoiceQuestion>? choice = null,
            global::System.Action<global::OpenRouter.DecisionsScoreQuestion>? score = null,
            global::System.Action<global::OpenRouter.DecisionsBoxQuestion>? box = null,
            global::System.Action<global::OpenRouter.DecisionsMultiChoiceQuestion>? multiChoice = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Noul is { } __value0)
            {
                noul?.Invoke(__value0);
            }
            else if (Choice is { } __value1)
            {
                choice?.Invoke(__value1);
            }
            else if (Score is { } __value2)
            {
                score?.Invoke(__value2);
            }
            else if (Box is { } __value3)
            {
                box?.Invoke(__value3);
            }
            else if (MultiChoice is { } __value4)
            {
                multiChoice?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Noul,
                typeof(global::OpenRouter.DecisionsNoulQuestion),
                Choice,
                typeof(global::OpenRouter.DecisionsChoiceQuestion),
                Score,
                typeof(global::OpenRouter.DecisionsScoreQuestion),
                Box,
                typeof(global::OpenRouter.DecisionsBoxQuestion),
                MultiChoice,
                typeof(global::OpenRouter.DecisionsMultiChoiceQuestion),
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
        public bool Equals(Questions other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsNoulQuestion?>.Default.Equals(Noul, other.Noul) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsChoiceQuestion?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsScoreQuestion?>.Default.Equals(Score, other.Score) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsBoxQuestion?>.Default.Equals(Box, other.Box) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsMultiChoiceQuestion?>.Default.Equals(MultiChoice, other.MultiChoice)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Questions obj1, Questions obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Questions>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Questions obj1, Questions obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Questions o && Equals(o);
        }
    }
}
