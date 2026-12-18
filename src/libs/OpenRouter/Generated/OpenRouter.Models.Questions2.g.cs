#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A typed question. `noul`, `choice`, `score` and `box` are the original Decisions questions, and `predicate` is another name for `noul`. `multi_choice` selects every option in `criteria` that applies, possibly none. The value types (`extract_text`, `extract_number`, `extract_date`, `extract_time`, `extract_datetime`, `extract_duration`, `extract_estimate`, `extract_forecast`) take their settings in `criteria`. `multi_extract_text`, `multi_extract_number` and `multi_extract_date` answer with several values.
    /// </summary>
    public readonly partial struct Questions2 : global::System.IEquatable<Questions2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType? Type { get; }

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
        /// Another name for a `noul` question. It is answered exactly as `noul` and its answer has type `noul`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1PredicateQuestion? Predicate { get; init; }
#else
        public global::OpenRouter.DecisionsV1PredicateQuestion? Predicate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Predicate))]
#endif
        public bool IsPredicate => Predicate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPredicate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.DecisionsV1PredicateQuestion? value)
        {
            value = Predicate;
            return IsPredicate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1PredicateQuestion PickPredicate() => Predicate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Predicate' but the value was {ToString()}.");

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
        /// A string read from the state.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractTextQuestion? ExtractText { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractTextQuestion? ExtractText { get; }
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
            out global::OpenRouter.DecisionsV1ExtractTextQuestion? value)
        {
            value = ExtractText;
            return IsExtractText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractTextQuestion PickExtractText() => ExtractText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractText' but the value was {ToString()}.");

        /// <summary>
        /// A number read or computed from the state.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractNumberQuestion? ExtractNumber { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractNumberQuestion? ExtractNumber { get; }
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
            out global::OpenRouter.DecisionsV1ExtractNumberQuestion? value)
        {
            value = ExtractNumber;
            return IsExtractNumber;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractNumberQuestion PickExtractNumber() => ExtractNumber is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractNumber' but the value was {ToString()}.");

        /// <summary>
        /// An ISO date (`YYYY-MM-DD`).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractDateQuestion? ExtractDate { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractDateQuestion? ExtractDate { get; }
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
            out global::OpenRouter.DecisionsV1ExtractDateQuestion? value)
        {
            value = ExtractDate;
            return IsExtractDate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractDateQuestion PickExtractDate() => ExtractDate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractDate' but the value was {ToString()}.");

        /// <summary>
        /// A time of day.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractTimeQuestion? ExtractTime { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractTimeQuestion? ExtractTime { get; }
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
            out global::OpenRouter.DecisionsV1ExtractTimeQuestion? value)
        {
            value = ExtractTime;
            return IsExtractTime;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractTimeQuestion PickExtractTime() => ExtractTime is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractTime' but the value was {ToString()}.");

        /// <summary>
        /// An ISO date and time.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractDatetimeQuestion? ExtractDatetime { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractDatetimeQuestion? ExtractDatetime { get; }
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
            out global::OpenRouter.DecisionsV1ExtractDatetimeQuestion? value)
        {
            value = ExtractDatetime;
            return IsExtractDatetime;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractDatetimeQuestion PickExtractDatetime() => ExtractDatetime is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractDatetime' but the value was {ToString()}.");

        /// <summary>
        /// A length of time.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractDurationQuestion? ExtractDuration { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractDurationQuestion? ExtractDuration { get; }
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
            out global::OpenRouter.DecisionsV1ExtractDurationQuestion? value)
        {
            value = ExtractDuration;
            return IsExtractDuration;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractDurationQuestion PickExtractDuration() => ExtractDuration is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractDuration' but the value was {ToString()}.");

        /// <summary>
        /// A number or date distribution between `criteria.min` and `criteria.max`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractEstimateQuestion? ExtractEstimate { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractEstimateQuestion? ExtractEstimate { get; }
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
            out global::OpenRouter.DecisionsV1ExtractEstimateQuestion? value)
        {
            value = ExtractEstimate;
            return IsExtractEstimate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractEstimateQuestion PickExtractEstimate() => ExtractEstimate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractEstimate' but the value was {ToString()}.");

        /// <summary>
        /// A list of strings. Of the current providers only Mercury reads `criteria.null_threshold` on a list; the others return 400 when it is set.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1MultiExtractTextQuestion? MultiExtractText { get; init; }
#else
        public global::OpenRouter.DecisionsV1MultiExtractTextQuestion? MultiExtractText { get; }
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
            out global::OpenRouter.DecisionsV1MultiExtractTextQuestion? value)
        {
            value = MultiExtractText;
            return IsMultiExtractText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1MultiExtractTextQuestion PickMultiExtractText() => MultiExtractText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiExtractText' but the value was {ToString()}.");

        /// <summary>
        /// A list of numbers. No current provider reads `criteria.null_threshold` on a list; setting it returns 400.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1MultiExtractNumberQuestion? MultiExtractNumber { get; init; }
#else
        public global::OpenRouter.DecisionsV1MultiExtractNumberQuestion? MultiExtractNumber { get; }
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
            out global::OpenRouter.DecisionsV1MultiExtractNumberQuestion? value)
        {
            value = MultiExtractNumber;
            return IsMultiExtractNumber;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1MultiExtractNumberQuestion PickMultiExtractNumber() => MultiExtractNumber is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiExtractNumber' but the value was {ToString()}.");

        /// <summary>
        /// A list of ISO dates. No current provider reads `criteria.null_threshold` on a list; setting it returns 400.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1MultiExtractDateQuestion? MultiExtractDate { get; init; }
#else
        public global::OpenRouter.DecisionsV1MultiExtractDateQuestion? MultiExtractDate { get; }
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
            out global::OpenRouter.DecisionsV1MultiExtractDateQuestion? value)
        {
            value = MultiExtractDate;
            return IsMultiExtractDate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1MultiExtractDateQuestion PickMultiExtractDate() => MultiExtractDate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiExtractDate' but the value was {ToString()}.");

        /// <summary>
        /// A forecast: one estimate per step, `criteria.horizon` steps of `criteria.interval`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.DecisionsV1ExtractForecastQuestion? ExtractForecast { get; init; }
#else
        public global::OpenRouter.DecisionsV1ExtractForecastQuestion? ExtractForecast { get; }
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
            out global::OpenRouter.DecisionsV1ExtractForecastQuestion? value)
        {
            value = ExtractForecast;
            return IsExtractForecast;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.DecisionsV1ExtractForecastQuestion PickExtractForecast() => ExtractForecast is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExtractForecast' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsNoulQuestion value) => new Questions2((global::OpenRouter.DecisionsNoulQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsNoulQuestion?(Questions2 @this) => @this.Noul;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsNoulQuestion? value)
        {
            Noul = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromNoul(global::OpenRouter.DecisionsNoulQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1PredicateQuestion value) => new Questions2((global::OpenRouter.DecisionsV1PredicateQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1PredicateQuestion?(Questions2 @this) => @this.Predicate;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1PredicateQuestion? value)
        {
            Predicate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromPredicate(global::OpenRouter.DecisionsV1PredicateQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsChoiceQuestion value) => new Questions2((global::OpenRouter.DecisionsChoiceQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsChoiceQuestion?(Questions2 @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsChoiceQuestion? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromChoice(global::OpenRouter.DecisionsChoiceQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsScoreQuestion value) => new Questions2((global::OpenRouter.DecisionsScoreQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsScoreQuestion?(Questions2 @this) => @this.Score;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsScoreQuestion? value)
        {
            Score = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromScore(global::OpenRouter.DecisionsScoreQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsBoxQuestion value) => new Questions2((global::OpenRouter.DecisionsBoxQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsBoxQuestion?(Questions2 @this) => @this.Box;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsBoxQuestion? value)
        {
            Box = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromBox(global::OpenRouter.DecisionsBoxQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsMultiChoiceQuestion value) => new Questions2((global::OpenRouter.DecisionsMultiChoiceQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsMultiChoiceQuestion?(Questions2 @this) => @this.MultiChoice;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsMultiChoiceQuestion? value)
        {
            MultiChoice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromMultiChoice(global::OpenRouter.DecisionsMultiChoiceQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1ExtractTextQuestion value) => new Questions2((global::OpenRouter.DecisionsV1ExtractTextQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractTextQuestion?(Questions2 @this) => @this.ExtractText;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1ExtractTextQuestion? value)
        {
            ExtractText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromExtractText(global::OpenRouter.DecisionsV1ExtractTextQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1ExtractNumberQuestion value) => new Questions2((global::OpenRouter.DecisionsV1ExtractNumberQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractNumberQuestion?(Questions2 @this) => @this.ExtractNumber;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1ExtractNumberQuestion? value)
        {
            ExtractNumber = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromExtractNumber(global::OpenRouter.DecisionsV1ExtractNumberQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1ExtractDateQuestion value) => new Questions2((global::OpenRouter.DecisionsV1ExtractDateQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractDateQuestion?(Questions2 @this) => @this.ExtractDate;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1ExtractDateQuestion? value)
        {
            ExtractDate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromExtractDate(global::OpenRouter.DecisionsV1ExtractDateQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1ExtractTimeQuestion value) => new Questions2((global::OpenRouter.DecisionsV1ExtractTimeQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractTimeQuestion?(Questions2 @this) => @this.ExtractTime;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1ExtractTimeQuestion? value)
        {
            ExtractTime = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromExtractTime(global::OpenRouter.DecisionsV1ExtractTimeQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1ExtractDatetimeQuestion value) => new Questions2((global::OpenRouter.DecisionsV1ExtractDatetimeQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractDatetimeQuestion?(Questions2 @this) => @this.ExtractDatetime;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1ExtractDatetimeQuestion? value)
        {
            ExtractDatetime = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromExtractDatetime(global::OpenRouter.DecisionsV1ExtractDatetimeQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1ExtractDurationQuestion value) => new Questions2((global::OpenRouter.DecisionsV1ExtractDurationQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractDurationQuestion?(Questions2 @this) => @this.ExtractDuration;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1ExtractDurationQuestion? value)
        {
            ExtractDuration = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromExtractDuration(global::OpenRouter.DecisionsV1ExtractDurationQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1ExtractEstimateQuestion value) => new Questions2((global::OpenRouter.DecisionsV1ExtractEstimateQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractEstimateQuestion?(Questions2 @this) => @this.ExtractEstimate;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1ExtractEstimateQuestion? value)
        {
            ExtractEstimate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromExtractEstimate(global::OpenRouter.DecisionsV1ExtractEstimateQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1MultiExtractTextQuestion value) => new Questions2((global::OpenRouter.DecisionsV1MultiExtractTextQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1MultiExtractTextQuestion?(Questions2 @this) => @this.MultiExtractText;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1MultiExtractTextQuestion? value)
        {
            MultiExtractText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromMultiExtractText(global::OpenRouter.DecisionsV1MultiExtractTextQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1MultiExtractNumberQuestion value) => new Questions2((global::OpenRouter.DecisionsV1MultiExtractNumberQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1MultiExtractNumberQuestion?(Questions2 @this) => @this.MultiExtractNumber;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1MultiExtractNumberQuestion? value)
        {
            MultiExtractNumber = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromMultiExtractNumber(global::OpenRouter.DecisionsV1MultiExtractNumberQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1MultiExtractDateQuestion value) => new Questions2((global::OpenRouter.DecisionsV1MultiExtractDateQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1MultiExtractDateQuestion?(Questions2 @this) => @this.MultiExtractDate;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1MultiExtractDateQuestion? value)
        {
            MultiExtractDate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromMultiExtractDate(global::OpenRouter.DecisionsV1MultiExtractDateQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions2(global::OpenRouter.DecisionsV1ExtractForecastQuestion value) => new Questions2((global::OpenRouter.DecisionsV1ExtractForecastQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.DecisionsV1ExtractForecastQuestion?(Questions2 @this) => @this.ExtractForecast;

        /// <summary>
        ///
        /// </summary>
        public Questions2(global::OpenRouter.DecisionsV1ExtractForecastQuestion? value)
        {
            ExtractForecast = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions2 FromExtractForecast(global::OpenRouter.DecisionsV1ExtractForecastQuestion? value) => new Questions2(value);

        /// <summary>
        ///
        /// </summary>
        public Questions2(
            global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType? type,
            global::OpenRouter.DecisionsNoulQuestion? noul,
            global::OpenRouter.DecisionsV1PredicateQuestion? predicate,
            global::OpenRouter.DecisionsChoiceQuestion? choice,
            global::OpenRouter.DecisionsScoreQuestion? score,
            global::OpenRouter.DecisionsBoxQuestion? box,
            global::OpenRouter.DecisionsMultiChoiceQuestion? multiChoice,
            global::OpenRouter.DecisionsV1ExtractTextQuestion? extractText,
            global::OpenRouter.DecisionsV1ExtractNumberQuestion? extractNumber,
            global::OpenRouter.DecisionsV1ExtractDateQuestion? extractDate,
            global::OpenRouter.DecisionsV1ExtractTimeQuestion? extractTime,
            global::OpenRouter.DecisionsV1ExtractDatetimeQuestion? extractDatetime,
            global::OpenRouter.DecisionsV1ExtractDurationQuestion? extractDuration,
            global::OpenRouter.DecisionsV1ExtractEstimateQuestion? extractEstimate,
            global::OpenRouter.DecisionsV1MultiExtractTextQuestion? multiExtractText,
            global::OpenRouter.DecisionsV1MultiExtractNumberQuestion? multiExtractNumber,
            global::OpenRouter.DecisionsV1MultiExtractDateQuestion? multiExtractDate,
            global::OpenRouter.DecisionsV1ExtractForecastQuestion? extractForecast
            )
        {
            Type = type;

            Noul = noul;
            Predicate = predicate;
            Choice = choice;
            Score = score;
            Box = box;
            MultiChoice = multiChoice;
            ExtractText = extractText;
            ExtractNumber = extractNumber;
            ExtractDate = extractDate;
            ExtractTime = extractTime;
            ExtractDatetime = extractDatetime;
            ExtractDuration = extractDuration;
            ExtractEstimate = extractEstimate;
            MultiExtractText = multiExtractText;
            MultiExtractNumber = multiExtractNumber;
            MultiExtractDate = multiExtractDate;
            ExtractForecast = extractForecast;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ExtractForecast as object ??
            MultiExtractDate as object ??
            MultiExtractNumber as object ??
            MultiExtractText as object ??
            ExtractEstimate as object ??
            ExtractDuration as object ??
            ExtractDatetime as object ??
            ExtractTime as object ??
            ExtractDate as object ??
            ExtractNumber as object ??
            ExtractText as object ??
            MultiChoice as object ??
            Box as object ??
            Score as object ??
            Choice as object ??
            Predicate as object ??
            Noul as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Noul?.ToString() ??
            Predicate?.ToString() ??
            Choice?.ToString() ??
            Score?.ToString() ??
            Box?.ToString() ??
            MultiChoice?.ToString() ??
            ExtractText?.ToString() ??
            ExtractNumber?.ToString() ??
            ExtractDate?.ToString() ??
            ExtractTime?.ToString() ??
            ExtractDatetime?.ToString() ??
            ExtractDuration?.ToString() ??
            ExtractEstimate?.ToString() ??
            MultiExtractText?.ToString() ??
            MultiExtractNumber?.ToString() ??
            MultiExtractDate?.ToString() ??
            ExtractForecast?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && IsMultiExtractNumber && !IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && IsMultiExtractDate && !IsExtractForecast || !IsNoul && !IsPredicate && !IsChoice && !IsScore && !IsBox && !IsMultiChoice && !IsExtractText && !IsExtractNumber && !IsExtractDate && !IsExtractTime && !IsExtractDatetime && !IsExtractDuration && !IsExtractEstimate && !IsMultiExtractText && !IsMultiExtractNumber && !IsMultiExtractDate && IsExtractForecast;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.DecisionsNoulQuestion, TResult>? noul = null,
            global::System.Func<global::OpenRouter.DecisionsV1PredicateQuestion, TResult>? predicate = null,
            global::System.Func<global::OpenRouter.DecisionsChoiceQuestion, TResult>? choice = null,
            global::System.Func<global::OpenRouter.DecisionsScoreQuestion, TResult>? score = null,
            global::System.Func<global::OpenRouter.DecisionsBoxQuestion, TResult>? box = null,
            global::System.Func<global::OpenRouter.DecisionsMultiChoiceQuestion, TResult>? multiChoice = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractTextQuestion, TResult>? extractText = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractNumberQuestion, TResult>? extractNumber = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractDateQuestion, TResult>? extractDate = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractTimeQuestion, TResult>? extractTime = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractDatetimeQuestion, TResult>? extractDatetime = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractDurationQuestion, TResult>? extractDuration = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractEstimateQuestion, TResult>? extractEstimate = null,
            global::System.Func<global::OpenRouter.DecisionsV1MultiExtractTextQuestion, TResult>? multiExtractText = null,
            global::System.Func<global::OpenRouter.DecisionsV1MultiExtractNumberQuestion, TResult>? multiExtractNumber = null,
            global::System.Func<global::OpenRouter.DecisionsV1MultiExtractDateQuestion, TResult>? multiExtractDate = null,
            global::System.Func<global::OpenRouter.DecisionsV1ExtractForecastQuestion, TResult>? extractForecast = null,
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
            else if (Predicate is { } __value1 && predicate != null)
            {
                return predicate(__value1);
            }
            else if (Choice is { } __value2 && choice != null)
            {
                return choice(__value2);
            }
            else if (Score is { } __value3 && score != null)
            {
                return score(__value3);
            }
            else if (Box is { } __value4 && box != null)
            {
                return box(__value4);
            }
            else if (MultiChoice is { } __value5 && multiChoice != null)
            {
                return multiChoice(__value5);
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
            else if (MultiExtractText is { } __value13 && multiExtractText != null)
            {
                return multiExtractText(__value13);
            }
            else if (MultiExtractNumber is { } __value14 && multiExtractNumber != null)
            {
                return multiExtractNumber(__value14);
            }
            else if (MultiExtractDate is { } __value15 && multiExtractDate != null)
            {
                return multiExtractDate(__value15);
            }
            else if (ExtractForecast is { } __value16 && extractForecast != null)
            {
                return extractForecast(__value16);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.DecisionsNoulQuestion>? noul = null,

            global::System.Action<global::OpenRouter.DecisionsV1PredicateQuestion>? predicate = null,

            global::System.Action<global::OpenRouter.DecisionsChoiceQuestion>? choice = null,

            global::System.Action<global::OpenRouter.DecisionsScoreQuestion>? score = null,

            global::System.Action<global::OpenRouter.DecisionsBoxQuestion>? box = null,

            global::System.Action<global::OpenRouter.DecisionsMultiChoiceQuestion>? multiChoice = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractTextQuestion>? extractText = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractNumberQuestion>? extractNumber = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractDateQuestion>? extractDate = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractTimeQuestion>? extractTime = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractDatetimeQuestion>? extractDatetime = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractDurationQuestion>? extractDuration = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractEstimateQuestion>? extractEstimate = null,

            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractTextQuestion>? multiExtractText = null,

            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractNumberQuestion>? multiExtractNumber = null,

            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractDateQuestion>? multiExtractDate = null,

            global::System.Action<global::OpenRouter.DecisionsV1ExtractForecastQuestion>? extractForecast = null,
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
            else if (Predicate is { } __value1)
            {
                predicate?.Invoke(__value1);
            }
            else if (Choice is { } __value2)
            {
                choice?.Invoke(__value2);
            }
            else if (Score is { } __value3)
            {
                score?.Invoke(__value3);
            }
            else if (Box is { } __value4)
            {
                box?.Invoke(__value4);
            }
            else if (MultiChoice is { } __value5)
            {
                multiChoice?.Invoke(__value5);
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
            else if (MultiExtractText is { } __value13)
            {
                multiExtractText?.Invoke(__value13);
            }
            else if (MultiExtractNumber is { } __value14)
            {
                multiExtractNumber?.Invoke(__value14);
            }
            else if (MultiExtractDate is { } __value15)
            {
                multiExtractDate?.Invoke(__value15);
            }
            else if (ExtractForecast is { } __value16)
            {
                extractForecast?.Invoke(__value16);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.DecisionsNoulQuestion>? noul = null,
            global::System.Action<global::OpenRouter.DecisionsV1PredicateQuestion>? predicate = null,
            global::System.Action<global::OpenRouter.DecisionsChoiceQuestion>? choice = null,
            global::System.Action<global::OpenRouter.DecisionsScoreQuestion>? score = null,
            global::System.Action<global::OpenRouter.DecisionsBoxQuestion>? box = null,
            global::System.Action<global::OpenRouter.DecisionsMultiChoiceQuestion>? multiChoice = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractTextQuestion>? extractText = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractNumberQuestion>? extractNumber = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractDateQuestion>? extractDate = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractTimeQuestion>? extractTime = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractDatetimeQuestion>? extractDatetime = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractDurationQuestion>? extractDuration = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractEstimateQuestion>? extractEstimate = null,
            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractTextQuestion>? multiExtractText = null,
            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractNumberQuestion>? multiExtractNumber = null,
            global::System.Action<global::OpenRouter.DecisionsV1MultiExtractDateQuestion>? multiExtractDate = null,
            global::System.Action<global::OpenRouter.DecisionsV1ExtractForecastQuestion>? extractForecast = null,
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
            else if (Predicate is { } __value1)
            {
                predicate?.Invoke(__value1);
            }
            else if (Choice is { } __value2)
            {
                choice?.Invoke(__value2);
            }
            else if (Score is { } __value3)
            {
                score?.Invoke(__value3);
            }
            else if (Box is { } __value4)
            {
                box?.Invoke(__value4);
            }
            else if (MultiChoice is { } __value5)
            {
                multiChoice?.Invoke(__value5);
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
            else if (MultiExtractText is { } __value13)
            {
                multiExtractText?.Invoke(__value13);
            }
            else if (MultiExtractNumber is { } __value14)
            {
                multiExtractNumber?.Invoke(__value14);
            }
            else if (MultiExtractDate is { } __value15)
            {
                multiExtractDate?.Invoke(__value15);
            }
            else if (ExtractForecast is { } __value16)
            {
                extractForecast?.Invoke(__value16);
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
                Predicate,
                typeof(global::OpenRouter.DecisionsV1PredicateQuestion),
                Choice,
                typeof(global::OpenRouter.DecisionsChoiceQuestion),
                Score,
                typeof(global::OpenRouter.DecisionsScoreQuestion),
                Box,
                typeof(global::OpenRouter.DecisionsBoxQuestion),
                MultiChoice,
                typeof(global::OpenRouter.DecisionsMultiChoiceQuestion),
                ExtractText,
                typeof(global::OpenRouter.DecisionsV1ExtractTextQuestion),
                ExtractNumber,
                typeof(global::OpenRouter.DecisionsV1ExtractNumberQuestion),
                ExtractDate,
                typeof(global::OpenRouter.DecisionsV1ExtractDateQuestion),
                ExtractTime,
                typeof(global::OpenRouter.DecisionsV1ExtractTimeQuestion),
                ExtractDatetime,
                typeof(global::OpenRouter.DecisionsV1ExtractDatetimeQuestion),
                ExtractDuration,
                typeof(global::OpenRouter.DecisionsV1ExtractDurationQuestion),
                ExtractEstimate,
                typeof(global::OpenRouter.DecisionsV1ExtractEstimateQuestion),
                MultiExtractText,
                typeof(global::OpenRouter.DecisionsV1MultiExtractTextQuestion),
                MultiExtractNumber,
                typeof(global::OpenRouter.DecisionsV1MultiExtractNumberQuestion),
                MultiExtractDate,
                typeof(global::OpenRouter.DecisionsV1MultiExtractDateQuestion),
                ExtractForecast,
                typeof(global::OpenRouter.DecisionsV1ExtractForecastQuestion),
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
        public bool Equals(Questions2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsNoulQuestion?>.Default.Equals(Noul, other.Noul) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1PredicateQuestion?>.Default.Equals(Predicate, other.Predicate) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsChoiceQuestion?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsScoreQuestion?>.Default.Equals(Score, other.Score) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsBoxQuestion?>.Default.Equals(Box, other.Box) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsMultiChoiceQuestion?>.Default.Equals(MultiChoice, other.MultiChoice) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractTextQuestion?>.Default.Equals(ExtractText, other.ExtractText) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractNumberQuestion?>.Default.Equals(ExtractNumber, other.ExtractNumber) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractDateQuestion?>.Default.Equals(ExtractDate, other.ExtractDate) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractTimeQuestion?>.Default.Equals(ExtractTime, other.ExtractTime) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractDatetimeQuestion?>.Default.Equals(ExtractDatetime, other.ExtractDatetime) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractDurationQuestion?>.Default.Equals(ExtractDuration, other.ExtractDuration) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractEstimateQuestion?>.Default.Equals(ExtractEstimate, other.ExtractEstimate) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1MultiExtractTextQuestion?>.Default.Equals(MultiExtractText, other.MultiExtractText) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1MultiExtractNumberQuestion?>.Default.Equals(MultiExtractNumber, other.MultiExtractNumber) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1MultiExtractDateQuestion?>.Default.Equals(MultiExtractDate, other.MultiExtractDate) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.DecisionsV1ExtractForecastQuestion?>.Default.Equals(ExtractForecast, other.ExtractForecast)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Questions2 obj1, Questions2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Questions2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Questions2 obj1, Questions2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Questions2 o && Equals(o);
        }
    }
}
