#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Citation or file annotation on an assistant message<br/>
    /// Example: {"type":"url_citation","url_citation":{"end_index":42,"start_index":0,"title":"OpenRouter docs","url":"https://openrouter.ai/docs"}}
    /// </summary>
    public readonly partial struct ChatAnnotation : global::System.IEquatable<ChatAnnotation>
    {
        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ChatAnnotationDiscriminatorType? Type { get; }

        /// <summary>
        /// File annotation with the parsed file content<br/>
        /// Example: {"file":{"content":[{"text":"Quarterly revenue grew 12%.","type":"text"}],"hash":"abc123","name":"report.pdf"},"type":"file"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ChatFileAnnotation? File { get; init; }
#else
        public global::OpenRouter.ChatFileAnnotation? File { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(File))]
#endif
        public bool IsFile => File != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFile(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ChatFileAnnotation? value)
        {
            value = File;
            return IsFile;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ChatFileAnnotation PickFile() => File is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'File' but the value was {ToString()}.");

        /// <summary>
        /// URL citation annotation<br/>
        /// Example: {"type":"url_citation","url_citation":{"end_index":42,"start_index":0,"title":"OpenRouter docs","url":"https://openrouter.ai/docs"}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ChatUrlCitationAnnotation? UrlCitation { get; init; }
#else
        public global::OpenRouter.ChatUrlCitationAnnotation? UrlCitation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UrlCitation))]
#endif
        public bool IsUrlCitation => UrlCitation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUrlCitation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ChatUrlCitationAnnotation? value)
        {
            value = UrlCitation;
            return IsUrlCitation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ChatUrlCitationAnnotation PickUrlCitation() => UrlCitation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UrlCitation' but the value was {ToString()}.");

        /// <summary>
        /// Web search citation annotation<br/>
        /// Example: {"type":"web_search_citation","web_search_citation":{"cited_text":"OpenRouter provides a unified API.","title":"OpenRouter docs","url":"https://openrouter.ai/docs"}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::OpenRouter.ChatWebSearchCitationAnnotation? WebSearchCitation { get; init; }
#else
        public global::OpenRouter.ChatWebSearchCitationAnnotation? WebSearchCitation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebSearchCitation))]
#endif
        public bool IsWebSearchCitation => WebSearchCitation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebSearchCitation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::OpenRouter.ChatWebSearchCitationAnnotation? value)
        {
            value = WebSearchCitation;
            return IsWebSearchCitation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::OpenRouter.ChatWebSearchCitationAnnotation PickWebSearchCitation() => WebSearchCitation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearchCitation' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ChatAnnotation(global::OpenRouter.ChatFileAnnotation value) => new ChatAnnotation((global::OpenRouter.ChatFileAnnotation?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ChatFileAnnotation?(ChatAnnotation @this) => @this.File;

        /// <summary>
        ///
        /// </summary>
        public ChatAnnotation(global::OpenRouter.ChatFileAnnotation? value)
        {
            File = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ChatAnnotation FromFile(global::OpenRouter.ChatFileAnnotation? value) => new ChatAnnotation(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ChatAnnotation(global::OpenRouter.ChatUrlCitationAnnotation value) => new ChatAnnotation((global::OpenRouter.ChatUrlCitationAnnotation?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ChatUrlCitationAnnotation?(ChatAnnotation @this) => @this.UrlCitation;

        /// <summary>
        ///
        /// </summary>
        public ChatAnnotation(global::OpenRouter.ChatUrlCitationAnnotation? value)
        {
            UrlCitation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ChatAnnotation FromUrlCitation(global::OpenRouter.ChatUrlCitationAnnotation? value) => new ChatAnnotation(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ChatAnnotation(global::OpenRouter.ChatWebSearchCitationAnnotation value) => new ChatAnnotation((global::OpenRouter.ChatWebSearchCitationAnnotation?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::OpenRouter.ChatWebSearchCitationAnnotation?(ChatAnnotation @this) => @this.WebSearchCitation;

        /// <summary>
        ///
        /// </summary>
        public ChatAnnotation(global::OpenRouter.ChatWebSearchCitationAnnotation? value)
        {
            WebSearchCitation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ChatAnnotation FromWebSearchCitation(global::OpenRouter.ChatWebSearchCitationAnnotation? value) => new ChatAnnotation(value);

        /// <summary>
        ///
        /// </summary>
        public ChatAnnotation(
            global::OpenRouter.ChatAnnotationDiscriminatorType? type,
            global::OpenRouter.ChatFileAnnotation? file,
            global::OpenRouter.ChatUrlCitationAnnotation? urlCitation,
            global::OpenRouter.ChatWebSearchCitationAnnotation? webSearchCitation
            )
        {
            Type = type;

            File = file;
            UrlCitation = urlCitation;
            WebSearchCitation = webSearchCitation;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            WebSearchCitation as object ??
            UrlCitation as object ??
            File as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            File?.ToString() ??
            UrlCitation?.ToString() ??
            WebSearchCitation?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsFile && !IsUrlCitation && !IsWebSearchCitation || !IsFile && IsUrlCitation && !IsWebSearchCitation || !IsFile && !IsUrlCitation && IsWebSearchCitation;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::OpenRouter.ChatFileAnnotation, TResult>? file = null,
            global::System.Func<global::OpenRouter.ChatUrlCitationAnnotation, TResult>? urlCitation = null,
            global::System.Func<global::OpenRouter.ChatWebSearchCitationAnnotation, TResult>? webSearchCitation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (File is { } __value0 && file != null)
            {
                return file(__value0);
            }
            else if (UrlCitation is { } __value1 && urlCitation != null)
            {
                return urlCitation(__value1);
            }
            else if (WebSearchCitation is { } __value2 && webSearchCitation != null)
            {
                return webSearchCitation(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::OpenRouter.ChatFileAnnotation>? file = null,

            global::System.Action<global::OpenRouter.ChatUrlCitationAnnotation>? urlCitation = null,

            global::System.Action<global::OpenRouter.ChatWebSearchCitationAnnotation>? webSearchCitation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (File is { } __value0)
            {
                file?.Invoke(__value0);
            }
            else if (UrlCitation is { } __value1)
            {
                urlCitation?.Invoke(__value1);
            }
            else if (WebSearchCitation is { } __value2)
            {
                webSearchCitation?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::OpenRouter.ChatFileAnnotation>? file = null,
            global::System.Action<global::OpenRouter.ChatUrlCitationAnnotation>? urlCitation = null,
            global::System.Action<global::OpenRouter.ChatWebSearchCitationAnnotation>? webSearchCitation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (File is { } __value0)
            {
                file?.Invoke(__value0);
            }
            else if (UrlCitation is { } __value1)
            {
                urlCitation?.Invoke(__value1);
            }
            else if (WebSearchCitation is { } __value2)
            {
                webSearchCitation?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                File,
                typeof(global::OpenRouter.ChatFileAnnotation),
                UrlCitation,
                typeof(global::OpenRouter.ChatUrlCitationAnnotation),
                WebSearchCitation,
                typeof(global::OpenRouter.ChatWebSearchCitationAnnotation),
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
        public bool Equals(ChatAnnotation other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ChatFileAnnotation?>.Default.Equals(File, other.File) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ChatUrlCitationAnnotation?>.Default.Equals(UrlCitation, other.UrlCitation) &&
                global::System.Collections.Generic.EqualityComparer<global::OpenRouter.ChatWebSearchCitationAnnotation?>.Default.Equals(WebSearchCitation, other.WebSearchCitation)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ChatAnnotation obj1, ChatAnnotation obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ChatAnnotation>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ChatAnnotation obj1, ChatAnnotation obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ChatAnnotation o && Equals(o);
        }
    }
}
