#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Signed download URL response for a request with `timestamp_granularities`, plus the requested timings.<br/>
    /// Example: {"characters":[{"end":0.064,"start":0,"text":"H"}],"expires_at":1748458800,"media_type":"audio/mpeg","url":"https://openrouter.ai/api/v1/audio/speech/media/abcdefghijklmnopqrstuvwxyz0123456789abcdefg"}
    /// </summary>
    public readonly partial struct SpeechTimedUrlResponse : global::System.IEquatable<SpeechTimedUrlResponse>
    {
        /// <summary>
        /// JSON response containing a signed download URL for generated speech audio.<br/>
        /// Example: {"expires_at":1748458800,"media_type":"audio/mpeg","url":"https://openrouter.ai/api/v1/audio/speech/media/abcdefghijklmnopqrstuvwxyz0123456789abcdefg"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.SpeechSignedUrlResponse? Signed { get; init; }
#else
        public global::OpenRouter.SpeechSignedUrlResponse? Signed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Signed))]
#endif
        public bool IsSigned => Signed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSigned(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.SpeechSignedUrlResponse? value)
        {
            value = Signed;
            return IsSigned;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.SpeechSignedUrlResponse PickSigned() => Signed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Signed' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.SpeechTimedUrlResponseVariant2? SpeechTimedUrlResponseVariant2 { get; init; }
#else
        public global::OpenRouter.SpeechTimedUrlResponseVariant2? SpeechTimedUrlResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SpeechTimedUrlResponseVariant2))]
#endif
        public bool IsSpeechTimedUrlResponseVariant2 => SpeechTimedUrlResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpeechTimedUrlResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.SpeechTimedUrlResponseVariant2? value)
        {
            value = SpeechTimedUrlResponseVariant2;
            return IsSpeechTimedUrlResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.SpeechTimedUrlResponseVariant2 PickSpeechTimedUrlResponseVariant2() => SpeechTimedUrlResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SpeechTimedUrlResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SpeechTimedUrlResponse(global::OpenRouter.SpeechSignedUrlResponse value) => new SpeechTimedUrlResponse((global::OpenRouter.SpeechSignedUrlResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.SpeechSignedUrlResponse?(SpeechTimedUrlResponse @this) => @this.Signed;

        /// <summary>
        ///
        /// </summary>
        public SpeechTimedUrlResponse(global::OpenRouter.SpeechSignedUrlResponse? value)
        {
            Signed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SpeechTimedUrlResponse FromSigned(global::OpenRouter.SpeechSignedUrlResponse? value) => new SpeechTimedUrlResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SpeechTimedUrlResponse(global::OpenRouter.SpeechTimedUrlResponseVariant2 value) => new SpeechTimedUrlResponse((global::OpenRouter.SpeechTimedUrlResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.SpeechTimedUrlResponseVariant2?(SpeechTimedUrlResponse @this) => @this.SpeechTimedUrlResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public SpeechTimedUrlResponse(global::OpenRouter.SpeechTimedUrlResponseVariant2? value)
        {
            SpeechTimedUrlResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SpeechTimedUrlResponse FromSpeechTimedUrlResponseVariant2(global::OpenRouter.SpeechTimedUrlResponseVariant2? value) => new SpeechTimedUrlResponse(value);

        /// <summary>
        ///
        /// </summary>
        public SpeechTimedUrlResponse(
            global::OpenRouter.SpeechSignedUrlResponse? signed,
            global::OpenRouter.SpeechTimedUrlResponseVariant2? speechTimedUrlResponseVariant2
            )
        {
            Signed = signed;
            SpeechTimedUrlResponseVariant2 = speechTimedUrlResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SpeechTimedUrlResponseVariant2 as object ??
            Signed as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Signed?.ToString() ??
            SpeechTimedUrlResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSigned && IsSpeechTimedUrlResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.SpeechSignedUrlResponse, TResult>? signed = null,
            global::System.Func<global::OpenRouter.SpeechTimedUrlResponseVariant2, TResult>? speechTimedUrlResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Signed is { } __value0 && signed != null)
            {
                return signed(__value0);
            }
            else if (SpeechTimedUrlResponseVariant2 is { } __value1 && speechTimedUrlResponseVariant2 != null)
            {
                return speechTimedUrlResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.SpeechSignedUrlResponse>? signed = null,

            global::System.Action<global::OpenRouter.SpeechTimedUrlResponseVariant2>? speechTimedUrlResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Signed is { } __value0)
            {
                signed?.Invoke(__value0);
            }
            else if (SpeechTimedUrlResponseVariant2 is { } __value1)
            {
                speechTimedUrlResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.SpeechSignedUrlResponse>? signed = null,
            global::System.Action<global::OpenRouter.SpeechTimedUrlResponseVariant2>? speechTimedUrlResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Signed is { } __value0)
            {
                signed?.Invoke(__value0);
            }
            else if (SpeechTimedUrlResponseVariant2 is { } __value1)
            {
                speechTimedUrlResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Signed,
                typeof(global::OpenRouter.SpeechSignedUrlResponse),
                SpeechTimedUrlResponseVariant2,
                typeof(global::OpenRouter.SpeechTimedUrlResponseVariant2),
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
        public bool Equals(SpeechTimedUrlResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.SpeechSignedUrlResponse?>.Default.Equals(Signed, other.Signed) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.SpeechTimedUrlResponseVariant2?>.Default.Equals(SpeechTimedUrlResponseVariant2, other.SpeechTimedUrlResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SpeechTimedUrlResponse obj1, SpeechTimedUrlResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SpeechTimedUrlResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SpeechTimedUrlResponse obj1, SpeechTimedUrlResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SpeechTimedUrlResponse o && Equals(o);
        }
    }
}
