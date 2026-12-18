#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A Decisions answer using a boolean, choice, multiple-choice, score, or image bounding-box evaluation, or a refusal of that question.
    /// </summary>
    public readonly partial struct Answers : global::System.IEquatable<Answers>
    {
        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsResponseAnswersDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsNoulAnswer? Noul { get; init; }
#else
        public global::OpenRouter.DecisionsNoulAnswer? Noul { get; }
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
            out global::OpenRouter.DecisionsNoulAnswer? value)
        {
            value = Noul;
            return IsNoul;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsNoulAnswer PickNoul() => Noul is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Noul' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsChoiceAnswer? Choice { get; init; }
#else
        public global::OpenRouter.DecisionsChoiceAnswer? Choice { get; }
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
            out global::OpenRouter.DecisionsChoiceAnswer? value)
        {
            value = Choice;
            return IsChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsChoiceAnswer PickChoice() => Choice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Choice' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsScoreAnswer? Score { get; init; }
#else
        public global::OpenRouter.DecisionsScoreAnswer? Score { get; }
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
            out global::OpenRouter.DecisionsScoreAnswer? value)
        {
            value = Score;
            return IsScore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsScoreAnswer PickScore() => Score is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Score' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsBoxAnswer? Box { get; init; }
#else
        public global::OpenRouter.DecisionsBoxAnswer? Box { get; }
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
            out global::OpenRouter.DecisionsBoxAnswer? value)
        {
            value = Box;
            return IsBox;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsBoxAnswer PickBox() => Box is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Box' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsMultiChoiceAnswer? MultiChoice { get; init; }
#else
        public global::OpenRouter.DecisionsMultiChoiceAnswer? MultiChoice { get; }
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
            out global::OpenRouter.DecisionsMultiChoiceAnswer? value)
        {
            value = MultiChoice;
            return IsMultiChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsMultiChoiceAnswer PickMultiChoice() => MultiChoice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiChoice' but the value was {ToString()}.");

        /// <summary>
        /// The provider declined to answer this question; no value or probabilities are returned. Other questions in the same request can still have answers.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsRefusalAnswer? Refusal { get; init; }
#else
        public global::OpenRouter.DecisionsRefusalAnswer? Refusal { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Refusal))]
#endif
        public bool IsRefusal => Refusal != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRefusal(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsRefusalAnswer? value)
        {
            value = Refusal;
            return IsRefusal;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsRefusalAnswer PickRefusal() => Refusal is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Refusal' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers(global::OpenRouter.DecisionsNoulAnswer value) => new Answers((global::OpenRouter.DecisionsNoulAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsNoulAnswer?(Answers @this) => @this.Noul;

        /// <summary>
        ///
        /// </summary>
        public Answers(global::OpenRouter.DecisionsNoulAnswer? value)
        {
            Noul = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers FromNoul(global::OpenRouter.DecisionsNoulAnswer? value) => new Answers(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers(global::OpenRouter.DecisionsChoiceAnswer value) => new Answers((global::OpenRouter.DecisionsChoiceAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsChoiceAnswer?(Answers @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public Answers(global::OpenRouter.DecisionsChoiceAnswer? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers FromChoice(global::OpenRouter.DecisionsChoiceAnswer? value) => new Answers(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers(global::OpenRouter.DecisionsScoreAnswer value) => new Answers((global::OpenRouter.DecisionsScoreAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsScoreAnswer?(Answers @this) => @this.Score;

        /// <summary>
        ///
        /// </summary>
        public Answers(global::OpenRouter.DecisionsScoreAnswer? value)
        {
            Score = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers FromScore(global::OpenRouter.DecisionsScoreAnswer? value) => new Answers(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers(global::OpenRouter.DecisionsBoxAnswer value) => new Answers((global::OpenRouter.DecisionsBoxAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsBoxAnswer?(Answers @this) => @this.Box;

        /// <summary>
        ///
        /// </summary>
        public Answers(global::OpenRouter.DecisionsBoxAnswer? value)
        {
            Box = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers FromBox(global::OpenRouter.DecisionsBoxAnswer? value) => new Answers(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers(global::OpenRouter.DecisionsMultiChoiceAnswer value) => new Answers((global::OpenRouter.DecisionsMultiChoiceAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsMultiChoiceAnswer?(Answers @this) => @this.MultiChoice;

        /// <summary>
        ///
        /// </summary>
        public Answers(global::OpenRouter.DecisionsMultiChoiceAnswer? value)
        {
            MultiChoice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers FromMultiChoice(global::OpenRouter.DecisionsMultiChoiceAnswer? value) => new Answers(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers(global::OpenRouter.DecisionsRefusalAnswer value) => new Answers((global::OpenRouter.DecisionsRefusalAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsRefusalAnswer?(Answers @this) => @this.Refusal;

        /// <summary>
        ///
        /// </summary>
        public Answers(global::OpenRouter.DecisionsRefusalAnswer? value)
        {
            Refusal = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers FromRefusal(global::OpenRouter.DecisionsRefusalAnswer? value) => new Answers(value);

        /// <summary>
        ///
        /// </summary>
        public Answers(
            global::OpenRouter.DecisionsResponseAnswersDiscriminatorType? type,
            global::OpenRouter.DecisionsNoulAnswer? noul,
            global::OpenRouter.DecisionsChoiceAnswer? choice,
            global::OpenRouter.DecisionsScoreAnswer? score,
            global::OpenRouter.DecisionsBoxAnswer? box,
            global::OpenRouter.DecisionsMultiChoiceAnswer? multiChoice,
            global::OpenRouter.DecisionsRefusalAnswer? refusal
            )
        {
            Type = type;

            Noul = noul;
            Choice = choice;
            Score = score;
            Box = box;
            MultiChoice = multiChoice;
            Refusal = refusal;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Refusal as object ??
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
            MultiChoice?.ToString() ??
            Refusal?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal || !IsNoul && IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal || !IsNoul && !IsChoice && IsScore && !IsBox && !IsMultiChoice && !IsRefusal || !IsNoul && !IsChoice && !IsScore && IsBox && !IsMultiChoice && !IsRefusal || !IsNoul && !IsChoice && !IsScore && !IsBox && IsMultiChoice && !IsRefusal || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && IsRefusal;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.DecisionsNoulAnswer, TResult>? noul = null,
            global::System.Func<global::OpenRouter.DecisionsChoiceAnswer, TResult>? choice = null,
            global::System.Func<global::OpenRouter.DecisionsScoreAnswer, TResult>? score = null,
            global::System.Func<global::OpenRouter.DecisionsBoxAnswer, TResult>? box = null,
            global::System.Func<global::OpenRouter.DecisionsMultiChoiceAnswer, TResult>? multiChoice = null,
            global::System.Func<global::OpenRouter.DecisionsRefusalAnswer, TResult>? refusal = null,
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
            else if (Refusal is { } __value5 && refusal != null)
            {
                return refusal(__value5);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.DecisionsNoulAnswer>? noul = null,

            global::System.Action<global::OpenRouter.DecisionsChoiceAnswer>? choice = null,

            global::System.Action<global::OpenRouter.DecisionsScoreAnswer>? score = null,

            global::System.Action<global::OpenRouter.DecisionsBoxAnswer>? box = null,

            global::System.Action<global::OpenRouter.DecisionsMultiChoiceAnswer>? multiChoice = null,

            global::System.Action<global::OpenRouter.DecisionsRefusalAnswer>? refusal = null,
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
            else if (Refusal is { } __value5)
            {
                refusal?.Invoke(__value5);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.DecisionsNoulAnswer>? noul = null,
            global::System.Action<global::OpenRouter.DecisionsChoiceAnswer>? choice = null,
            global::System.Action<global::OpenRouter.DecisionsScoreAnswer>? score = null,
            global::System.Action<global::OpenRouter.DecisionsBoxAnswer>? box = null,
            global::System.Action<global::OpenRouter.DecisionsMultiChoiceAnswer>? multiChoice = null,
            global::System.Action<global::OpenRouter.DecisionsRefusalAnswer>? refusal = null,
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
            else if (Refusal is { } __value5)
            {
                refusal?.Invoke(__value5);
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
                typeof(global::OpenRouter.DecisionsNoulAnswer),
                Choice,
                typeof(global::OpenRouter.DecisionsChoiceAnswer),
                Score,
                typeof(global::OpenRouter.DecisionsScoreAnswer),
                Box,
                typeof(global::OpenRouter.DecisionsBoxAnswer),
                MultiChoice,
                typeof(global::OpenRouter.DecisionsMultiChoiceAnswer),
                Refusal,
                typeof(global::OpenRouter.DecisionsRefusalAnswer),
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
        public bool Equals(Answers other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsNoulAnswer?>.Default.Equals(Noul, other.Noul) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsChoiceAnswer?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsScoreAnswer?>.Default.Equals(Score, other.Score) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsBoxAnswer?>.Default.Equals(Box, other.Box) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsMultiChoiceAnswer?>.Default.Equals(MultiChoice, other.MultiChoice) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsRefusalAnswer?>.Default.Equals(Refusal, other.Refusal)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Answers obj1, Answers obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Answers>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Answers obj1, Answers obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Answers o && Equals(o);
        }
    }
}
