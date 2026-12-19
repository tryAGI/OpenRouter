
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ResponsesInputAudioFormatType : global::System.IEquatable<ResponsesInputAudioFormatType>
    {
        /// <summary>
        ///
        /// </summary>
        public ResponsesInputAudioFormatType(string value)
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
        public static ResponsesInputAudioFormatType AudioMp4 { get; } = new("audio/mp4");

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputAudioFormatType AudioMpeg { get; } = new("audio/mpeg");

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputAudioFormatType AudioOgg { get; } = new("audio/ogg");

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputAudioFormatType AudioPcm { get; } = new("audio/pcm");

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputAudioFormatType AudioWav { get; } = new("audio/wav");

        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputAudioFormatType AudioWebm { get; } = new("audio/webm");
        /// <summary>
        ///
        /// </summary>
        public static ResponsesInputAudioFormatType FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "audio/mp4" => AudioMp4,
                "audio/mpeg" => AudioMpeg,
                "audio/ogg" => AudioOgg,
                "audio/pcm" => AudioPcm,
                "audio/wav" => AudioWav,
                "audio/webm" => AudioWebm,
                _ => new ResponsesInputAudioFormatType(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "audio/mp4" => true,
            "audio/mpeg" => true,
            "audio/ogg" => true,
            "audio/pcm" => true,
            "audio/wav" => true,
            "audio/webm" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ResponsesInputAudioFormatType other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponsesInputAudioFormatType other && Equals(other);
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
        public static bool operator ==(ResponsesInputAudioFormatType left, ResponsesInputAudioFormatType right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponsesInputAudioFormatType left, ResponsesInputAudioFormatType right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesInputAudioFormatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesInputAudioFormatType value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesInputAudioFormatType? ToEnum(string value)
        {
            return ResponsesInputAudioFormatType.FromValue(value);
        }
    }
}