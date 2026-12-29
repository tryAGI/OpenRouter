
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PricingEntryBillable : global::System.IEquatable<PricingEntryBillable>
    {
        /// <summary>
        ///
        /// </summary>
        public PricingEntryBillable(string value)
        {
            Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        ///
        /// </summary>
        public string Value { get; }
        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable CodeExecution { get; } = new("code_execution");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable InputAudio { get; } = new("input_audio");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable InputFile { get; } = new("input_file");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable InputFont { get; } = new("input_font");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable InputImage { get; } = new("input_image");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable InputReference { get; } = new("input_reference");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable InputText { get; } = new("input_text");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable InputVideo { get; } = new("input_video");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable Output3d { get; } = new("output_3d");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable OutputAudio { get; } = new("output_audio");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable OutputImage { get; } = new("output_image");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable OutputText { get; } = new("output_text");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable OutputVideo { get; } = new("output_video");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable Request { get; } = new("request");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable Search { get; } = new("search");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable Session { get; } = new("session");

        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable WebSearch { get; } = new("web_search");
        /// <summary>
        ///
        /// </summary>
        public static PricingEntryBillable FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "code_execution" => CodeExecution,
                "input_audio" => InputAudio,
                "input_file" => InputFile,
                "input_font" => InputFont,
                "input_image" => InputImage,
                "input_reference" => InputReference,
                "input_text" => InputText,
                "input_video" => InputVideo,
                "output_3d" => Output3d,
                "output_audio" => OutputAudio,
                "output_image" => OutputImage,
                "output_text" => OutputText,
                "output_video" => OutputVideo,
                "request" => Request,
                "search" => Search,
                "session" => Session,
                "web_search" => WebSearch,
                _ => new PricingEntryBillable(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "code_execution" => true,
            "input_audio" => true,
            "input_file" => true,
            "input_font" => true,
            "input_image" => true,
            "input_reference" => true,
            "input_text" => true,
            "input_video" => true,
            "output_3d" => true,
            "output_audio" => true,
            "output_image" => true,
            "output_text" => true,
            "output_video" => true,
            "request" => true,
            "search" => true,
            "session" => true,
            "web_search" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(PricingEntryBillable other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PricingEntryBillable other && Equals(other);
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            return global::System.StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PricingEntryBillable left, PricingEntryBillable right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PricingEntryBillable left, PricingEntryBillable right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PricingEntryBillableExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PricingEntryBillable value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PricingEntryBillable? ToEnum(string value)
        {
            return PricingEntryBillable.FromValue(value);
        }
    }
}