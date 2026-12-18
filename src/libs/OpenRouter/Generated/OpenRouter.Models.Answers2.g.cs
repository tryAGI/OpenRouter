#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// The answer to one question, typed like the question, or a refusal of that question.
    /// </summary>
    public readonly partial struct Answers2 : global::System.IEquatable<Answers2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType? Type { get; }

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
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractTextAnswer? ExtractText { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractTextAnswer? ExtractText { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExtractText))]
#endif
        public bool IsExtractText => ExtractText != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExtractText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1ExtractTextAnswer? value)
        {
            value = ExtractText;
            return IsExtractText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractTextAnswer PickExtractText() => ExtractText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractText' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractNumberAnswer? ExtractNumber { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractNumberAnswer? ExtractNumber { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExtractNumber))]
#endif
        public bool IsExtractNumber => ExtractNumber != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExtractNumber(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1ExtractNumberAnswer? value)
        {
            value = ExtractNumber;
            return IsExtractNumber;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractNumberAnswer PickExtractNumber() => ExtractNumber is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractNumber' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractDateAnswer? ExtractDate { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractDateAnswer? ExtractDate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExtractDate))]
#endif
        public bool IsExtractDate => ExtractDate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExtractDate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1ExtractDateAnswer? value)
        {
            value = ExtractDate;
            return IsExtractDate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractDateAnswer PickExtractDate() => ExtractDate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractDate' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractTimeAnswer? ExtractTime { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractTimeAnswer? ExtractTime { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExtractTime))]
#endif
        public bool IsExtractTime => ExtractTime != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExtractTime(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1ExtractTimeAnswer? value)
        {
            value = ExtractTime;
            return IsExtractTime;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractTimeAnswer PickExtractTime() => ExtractTime is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractTime' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractDatetimeAnswer? ExtractDatetime { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractDatetimeAnswer? ExtractDatetime { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExtractDatetime))]
#endif
        public bool IsExtractDatetime => ExtractDatetime != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExtractDatetime(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1ExtractDatetimeAnswer? value)
        {
            value = ExtractDatetime;
            return IsExtractDatetime;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractDatetimeAnswer PickExtractDatetime() => ExtractDatetime is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractDatetime' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractDurationAnswer? ExtractDuration { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractDurationAnswer? ExtractDuration { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExtractDuration))]
#endif
        public bool IsExtractDuration => ExtractDuration != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExtractDuration(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1ExtractDurationAnswer? value)
        {
            value = ExtractDuration;
            return IsExtractDuration;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractDurationAnswer PickExtractDuration() => ExtractDuration is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractDuration' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractEstimateAnswer? ExtractEstimate { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractEstimateAnswer? ExtractEstimate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExtractEstimate))]
#endif
        public bool IsExtractEstimate => ExtractEstimate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExtractEstimate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1ExtractEstimateAnswer? value)
        {
            value = ExtractEstimate;
            return IsExtractEstimate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractEstimateAnswer PickExtractEstimate() => ExtractEstimate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractEstimate' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractForecastAnswer? ExtractForecast { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractForecastAnswer? ExtractForecast { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExtractForecast))]
#endif
        public bool IsExtractForecast => ExtractForecast != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExtractForecast(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1ExtractForecastAnswer? value)
        {
            value = ExtractForecast;
            return IsExtractForecast;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractForecastAnswer PickExtractForecast() => ExtractForecast is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractForecast' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1MultiExtractTextAnswer? MultiExtractText { get; init; }
#else
        public global::OpenRouter.DecisionsV1MultiExtractTextAnswer? MultiExtractText { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MultiExtractText))]
#endif
        public bool IsMultiExtractText => MultiExtractText != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMultiExtractText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1MultiExtractTextAnswer? value)
        {
            value = MultiExtractText;
            return IsMultiExtractText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1MultiExtractTextAnswer PickMultiExtractText() => MultiExtractText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiExtractText' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1MultiExtractNumberAnswer? MultiExtractNumber { get; init; }
#else
        public global::OpenRouter.DecisionsV1MultiExtractNumberAnswer? MultiExtractNumber { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MultiExtractNumber))]
#endif
        public bool IsMultiExtractNumber => MultiExtractNumber != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMultiExtractNumber(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1MultiExtractNumberAnswer? value)
        {
            value = MultiExtractNumber;
            return IsMultiExtractNumber;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1MultiExtractNumberAnswer PickMultiExtractNumber() => MultiExtractNumber is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiExtractNumber' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1MultiExtractDateAnswer? MultiExtractDate { get; init; }
#else
        public global::OpenRouter.DecisionsV1MultiExtractDateAnswer? MultiExtractDate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MultiExtractDate))]
#endif
        public bool IsMultiExtractDate => MultiExtractDate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMultiExtractDate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1MultiExtractDateAnswer? value)
        {
            value = MultiExtractDate;
            return IsMultiExtractDate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1MultiExtractDateAnswer PickMultiExtractDate() => MultiExtractDate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiExtractDate' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsNoulAnswer value) => new Answers2((global::OpenRouter.DecisionsNoulAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsNoulAnswer?(Answers2 @this) => @this.Noul;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsNoulAnswer? value)
        {
            Noul = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromNoul(global::OpenRouter.DecisionsNoulAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsChoiceAnswer value) => new Answers2((global::OpenRouter.DecisionsChoiceAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsChoiceAnswer?(Answers2 @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsChoiceAnswer? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromChoice(global::OpenRouter.DecisionsChoiceAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsScoreAnswer value) => new Answers2((global::OpenRouter.DecisionsScoreAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsScoreAnswer?(Answers2 @this) => @this.Score;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsScoreAnswer? value)
        {
            Score = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromScore(global::OpenRouter.DecisionsScoreAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsBoxAnswer value) => new Answers2((global::OpenRouter.DecisionsBoxAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsBoxAnswer?(Answers2 @this) => @this.Box;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsBoxAnswer? value)
        {
            Box = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromBox(global::OpenRouter.DecisionsBoxAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsMultiChoiceAnswer value) => new Answers2((global::OpenRouter.DecisionsMultiChoiceAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsMultiChoiceAnswer?(Answers2 @this) => @this.MultiChoice;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsMultiChoiceAnswer? value)
        {
            MultiChoice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromMultiChoice(global::OpenRouter.DecisionsMultiChoiceAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsRefusalAnswer value) => new Answers2((global::OpenRouter.DecisionsRefusalAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsRefusalAnswer?(Answers2 @this) => @this.Refusal;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsRefusalAnswer? value)
        {
            Refusal = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromRefusal(global::OpenRouter.DecisionsRefusalAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1ExtractTextAnswer value) => new Answers2((global::OpenRouter.DecisionsV1ExtractTextAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractTextAnswer?(Answers2 @this) => @this.ExtractText;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1ExtractTextAnswer? value)
        {
            ExtractText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromExtractText(global::OpenRouter.DecisionsV1ExtractTextAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1ExtractNumberAnswer value) => new Answers2((global::OpenRouter.DecisionsV1ExtractNumberAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractNumberAnswer?(Answers2 @this) => @this.ExtractNumber;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1ExtractNumberAnswer? value)
        {
            ExtractNumber = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromExtractNumber(global::OpenRouter.DecisionsV1ExtractNumberAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1ExtractDateAnswer value) => new Answers2((global::OpenRouter.DecisionsV1ExtractDateAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractDateAnswer?(Answers2 @this) => @this.ExtractDate;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1ExtractDateAnswer? value)
        {
            ExtractDate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromExtractDate(global::OpenRouter.DecisionsV1ExtractDateAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1ExtractTimeAnswer value) => new Answers2((global::OpenRouter.DecisionsV1ExtractTimeAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractTimeAnswer?(Answers2 @this) => @this.ExtractTime;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1ExtractTimeAnswer? value)
        {
            ExtractTime = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromExtractTime(global::OpenRouter.DecisionsV1ExtractTimeAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1ExtractDatetimeAnswer value) => new Answers2((global::OpenRouter.DecisionsV1ExtractDatetimeAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractDatetimeAnswer?(Answers2 @this) => @this.ExtractDatetime;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1ExtractDatetimeAnswer? value)
        {
            ExtractDatetime = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromExtractDatetime(global::OpenRouter.DecisionsV1ExtractDatetimeAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1ExtractDurationAnswer value) => new Answers2((global::OpenRouter.DecisionsV1ExtractDurationAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractDurationAnswer?(Answers2 @this) => @this.ExtractDuration;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1ExtractDurationAnswer? value)
        {
            ExtractDuration = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromExtractDuration(global::OpenRouter.DecisionsV1ExtractDurationAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1ExtractEstimateAnswer value) => new Answers2((global::OpenRouter.DecisionsV1ExtractEstimateAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractEstimateAnswer?(Answers2 @this) => @this.ExtractEstimate;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1ExtractEstimateAnswer? value)
        {
            ExtractEstimate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromExtractEstimate(global::OpenRouter.DecisionsV1ExtractEstimateAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1ExtractForecastAnswer value) => new Answers2((global::OpenRouter.DecisionsV1ExtractForecastAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractForecastAnswer?(Answers2 @this) => @this.ExtractForecast;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1ExtractForecastAnswer? value)
        {
            ExtractForecast = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromExtractForecast(global::OpenRouter.DecisionsV1ExtractForecastAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1MultiExtractTextAnswer value) => new Answers2((global::OpenRouter.DecisionsV1MultiExtractTextAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1MultiExtractTextAnswer?(Answers2 @this) => @this.MultiExtractText;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1MultiExtractTextAnswer? value)
        {
            MultiExtractText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromMultiExtractText(global::OpenRouter.DecisionsV1MultiExtractTextAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1MultiExtractNumberAnswer value) => new Answers2((global::OpenRouter.DecisionsV1MultiExtractNumberAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1MultiExtractNumberAnswer?(Answers2 @this) => @this.MultiExtractNumber;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1MultiExtractNumberAnswer? value)
        {
            MultiExtractNumber = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromMultiExtractNumber(global::OpenRouter.DecisionsV1MultiExtractNumberAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers2(global::OpenRouter.DecisionsV1MultiExtractDateAnswer value) => new Answers2((global::OpenRouter.DecisionsV1MultiExtractDateAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1MultiExtractDateAnswer?(Answers2 @this) => @this.MultiExtractDate;

        /// <summary>
        ///
        /// </summary>
        public Answers2(global::OpenRouter.DecisionsV1MultiExtractDateAnswer? value)
        {
            MultiExtractDate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers2 FromMultiExtractDate(global::OpenRouter.DecisionsV1MultiExtractDateAnswer? value) => new Answers2(value);

        /// <summary>
        ///
        /// </summary>
        public Answers2(
            global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType? type,
            global::OpenRouter.DecisionsNoulAnswer? noul,
            global::OpenRouter.DecisionsChoiceAnswer? choice,
            global::OpenRouter.DecisionsScoreAnswer? score,
            global::OpenRouter.DecisionsBoxAnswer? box,
            global::OpenRouter.DecisionsMultiChoiceAnswer? multiChoice,
            global::OpenRouter.DecisionsRefusalAnswer? refusal,
            global::OpenRouter.DecisionsV1ExtractTextAnswer? extractText,
            global::OpenRouter.DecisionsV1ExtractNumberAnswer? extractNumber,
            global::OpenRouter.DecisionsV1ExtractDateAnswer? extractDate,
            global::OpenRouter.DecisionsV1ExtractTimeAnswer? extractTime,
            global::OpenRouter.DecisionsV1ExtractDatetimeAnswer? extractDatetime,
            global::OpenRouter.DecisionsV1ExtractDurationAnswer? extractDuration,
            global::OpenRouter.DecisionsV1ExtractEstimateAnswer? extractEstimate,
            global::OpenRouter.DecisionsV1ExtractForecastAnswer? extractForecast,
            global::OpenRouter.DecisionsV1MultiExtractTextAnswer? multiExtractText,
            global::OpenRouter.DecisionsV1MultiExtractNumberAnswer? multiExtractNumber,
            global::OpenRouter.DecisionsV1MultiExtractDateAnswer? multiExtractDate
            )
        {
            Type = type;

            Noul = noul;
            Choice = choice;
            Score = score;
            Box = box;
            MultiChoice = multiChoice;
            Refusal = refusal;
            ExtractText = extractText;
            ExtractNumber = extractNumber;
            ExtractDate = extractDate;
            ExtractTime = extractTime;
            ExtractDatetime = extractDatetime;
            ExtractDuration = extractDuration;
            ExtractEstimate = extractEstimate;
            ExtractForecast = extractForecast;
            MultiExtractText = multiExtractText;
            MultiExtractNumber = multiExtractNumber;
            MultiExtractDate = multiExtractDate;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            MultiExtractDate as object ??
            MultiExtractNumber as object ??
            MultiExtractText as object ??
            ExtractForecast as object ??
            ExtractEstimate as object ??
            ExtractDuration as object ??
            ExtractDatetime as object ??
            ExtractTime as object ??
            ExtractDate as object ??
            ExtractNumber as object ??
            ExtractText as object ??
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
            Refusal?.ToString() ??
            ExtractText?.ToString() ??
            ExtractNumber?.ToString() ??
            ExtractDate?.ToString() ??
            ExtractTime?.ToString() ??
            ExtractDatetime?.ToString() ??
            ExtractDuration?.ToString() ??
            ExtractEstimate?.ToString() ??
            ExtractForecast?.ToString() ??
            MultiExtractText?.ToString() ??
            MultiExtractNumber?.ToString() ??
            MultiExtractDate?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && IsMultiExtractNumber && !IsMultiExtractDate || !IsNoul && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsRefusal && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsExtractForecast && !IsMultiExtractText && !IsMultiExtractNumber && IsMultiExtractDate;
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
            global::System.Func<global::OpenRouter.DecisionsV1ExtractTextAnswer, TResult>? extractText = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractNumberAnswer, TResult>? extractNumber = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractDateAnswer, TResult>? extractDate = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractTimeAnswer, TResult>? extractTime = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractDatetimeAnswer, TResult>? extractDatetime = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractDurationAnswer, TResult>? extractDuration = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractEstimateAnswer, TResult>? extractEstimate = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractForecastAnswer, TResult>? extractForecast = null,
            global::System.Func<global::OpenRouter.DecisionsV1MultiExtractTextAnswer, TResult>? multiExtractText = null,
            global::System.Func<global::OpenRouter.DecisionsV1MultiExtractNumberAnswer, TResult>? multiExtractNumber = null,
            global::System.Func<global::OpenRouter.DecisionsV1MultiExtractDateAnswer, TResult>? multiExtractDate = null,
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
            else if (ExtractText is { } __value6 && extractText != null)
            {
                return extractText(__value6);
            }
            else if (ExtractNumber is { } __value7 && extractNumber != null)
            {
                return extractNumber(__value7);
            }
            else if (ExtractDate is { } __value8 && extractDate != null)
            {
                return extractDate(__value8);
            }
            else if (ExtractTime is { } __value9 && extractTime != null)
            {
                return extractTime(__value9);
            }
            else if (ExtractDatetime is { } __value10 && extractDatetime != null)
            {
                return extractDatetime(__value10);
            }
            else if (ExtractDuration is { } __value11 && extractDuration != null)
            {
                return extractDuration(__value11);
            }
            else if (ExtractEstimate is { } __value12 && extractEstimate != null)
            {
                return extractEstimate(__value12);
            }
            else if (ExtractForecast is { } __value13 && extractForecast != null)
            {
                return extractForecast(__value13);
            }
            else if (MultiExtractText is { } __value14 && multiExtractText != null)
            {
                return multiExtractText(__value14);
            }
            else if (MultiExtractNumber is { } __value15 && multiExtractNumber != null)
            {
                return multiExtractNumber(__value15);
            }
            else if (MultiExtractDate is { } __value16 && multiExtractDate != null)
            {
                return multiExtractDate(__value16);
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

            global::System.Action<global::OpenRouter.DecisionsV1ExtractTextAnswer>? extractText = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractNumberAnswer>? extractNumber = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractDateAnswer>? extractDate = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractTimeAnswer>? extractTime = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractDatetimeAnswer>? extractDatetime = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractDurationAnswer>? extractDuration = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractEstimateAnswer>? extractEstimate = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractForecastAnswer>? extractForecast = null,

            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractTextAnswer>? multiExtractText = null,

            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractNumberAnswer>? multiExtractNumber = null,

            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractDateAnswer>? multiExtractDate = null,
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
            else if (ExtractText is { } __value6)
            {
                extractText?.Invoke(__value6);
            }
            else if (ExtractNumber is { } __value7)
            {
                extractNumber?.Invoke(__value7);
            }
            else if (ExtractDate is { } __value8)
            {
                extractDate?.Invoke(__value8);
            }
            else if (ExtractTime is { } __value9)
            {
                extractTime?.Invoke(__value9);
            }
            else if (ExtractDatetime is { } __value10)
            {
                extractDatetime?.Invoke(__value10);
            }
            else if (ExtractDuration is { } __value11)
            {
                extractDuration?.Invoke(__value11);
            }
            else if (ExtractEstimate is { } __value12)
            {
                extractEstimate?.Invoke(__value12);
            }
            else if (ExtractForecast is { } __value13)
            {
                extractForecast?.Invoke(__value13);
            }
            else if (MultiExtractText is { } __value14)
            {
                multiExtractText?.Invoke(__value14);
            }
            else if (MultiExtractNumber is { } __value15)
            {
                multiExtractNumber?.Invoke(__value15);
            }
            else if (MultiExtractDate is { } __value16)
            {
                multiExtractDate?.Invoke(__value16);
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
            global::System.Action<global::OpenRouter.DecisionsV1ExtractTextAnswer>? extractText = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractNumberAnswer>? extractNumber = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractDateAnswer>? extractDate = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractTimeAnswer>? extractTime = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractDatetimeAnswer>? extractDatetime = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractDurationAnswer>? extractDuration = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractEstimateAnswer>? extractEstimate = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractForecastAnswer>? extractForecast = null,
            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractTextAnswer>? multiExtractText = null,
            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractNumberAnswer>? multiExtractNumber = null,
            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractDateAnswer>? multiExtractDate = null,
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
            else if (ExtractText is { } __value6)
            {
                extractText?.Invoke(__value6);
            }
            else if (ExtractNumber is { } __value7)
            {
                extractNumber?.Invoke(__value7);
            }
            else if (ExtractDate is { } __value8)
            {
                extractDate?.Invoke(__value8);
            }
            else if (ExtractTime is { } __value9)
            {
                extractTime?.Invoke(__value9);
            }
            else if (ExtractDatetime is { } __value10)
            {
                extractDatetime?.Invoke(__value10);
            }
            else if (ExtractDuration is { } __value11)
            {
                extractDuration?.Invoke(__value11);
            }
            else if (ExtractEstimate is { } __value12)
            {
                extractEstimate?.Invoke(__value12);
            }
            else if (ExtractForecast is { } __value13)
            {
                extractForecast?.Invoke(__value13);
            }
            else if (MultiExtractText is { } __value14)
            {
                multiExtractText?.Invoke(__value14);
            }
            else if (MultiExtractNumber is { } __value15)
            {
                multiExtractNumber?.Invoke(__value15);
            }
            else if (MultiExtractDate is { } __value16)
            {
                multiExtractDate?.Invoke(__value16);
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
                ExtractText,
                typeof(global::OpenRouter.DecisionsV1ExtractTextAnswer),
                ExtractNumber,
                typeof(global::OpenRouter.DecisionsV1ExtractNumberAnswer),
                ExtractDate,
                typeof(global::OpenRouter.DecisionsV1ExtractDateAnswer),
                ExtractTime,
                typeof(global::OpenRouter.DecisionsV1ExtractTimeAnswer),
                ExtractDatetime,
                typeof(global::OpenRouter.DecisionsV1ExtractDatetimeAnswer),
                ExtractDuration,
                typeof(global::OpenRouter.DecisionsV1ExtractDurationAnswer),
                ExtractEstimate,
                typeof(global::OpenRouter.DecisionsV1ExtractEstimateAnswer),
                ExtractForecast,
                typeof(global::OpenRouter.DecisionsV1ExtractForecastAnswer),
                MultiExtractText,
                typeof(global::OpenRouter.DecisionsV1MultiExtractTextAnswer),
                MultiExtractNumber,
                typeof(global::OpenRouter.DecisionsV1MultiExtractNumberAnswer),
                MultiExtractDate,
                typeof(global::OpenRouter.DecisionsV1MultiExtractDateAnswer),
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
        public bool Equals(Answers2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsNoulAnswer?>.Default.Equals(Noul, other.Noul) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsChoiceAnswer?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsScoreAnswer?>.Default.Equals(Score, other.Score) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsBoxAnswer?>.Default.Equals(Box, other.Box) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsMultiChoiceAnswer?>.Default.Equals(MultiChoice, other.MultiChoice) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsRefusalAnswer?>.Default.Equals(Refusal, other.Refusal) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractTextAnswer?>.Default.Equals(ExtractText, other.ExtractText) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractNumberAnswer?>.Default.Equals(ExtractNumber, other.ExtractNumber) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractDateAnswer?>.Default.Equals(ExtractDate, other.ExtractDate) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractTimeAnswer?>.Default.Equals(ExtractTime, other.ExtractTime) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractDatetimeAnswer?>.Default.Equals(ExtractDatetime, other.ExtractDatetime) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractDurationAnswer?>.Default.Equals(ExtractDuration, other.ExtractDuration) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractEstimateAnswer?>.Default.Equals(ExtractEstimate, other.ExtractEstimate) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractForecastAnswer?>.Default.Equals(ExtractForecast, other.ExtractForecast) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1MultiExtractTextAnswer?>.Default.Equals(MultiExtractText, other.MultiExtractText) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1MultiExtractNumberAnswer?>.Default.Equals(MultiExtractNumber, other.MultiExtractNumber) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1MultiExtractDateAnswer?>.Default.Equals(MultiExtractDate, other.MultiExtractDate)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Answers2 obj1, Answers2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Answers2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Answers2 obj1, Answers2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Answers2 o && Equals(o);
        }
    }
}
