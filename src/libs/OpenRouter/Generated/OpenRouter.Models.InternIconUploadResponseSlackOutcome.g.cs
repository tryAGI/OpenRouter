
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// Whether the icon also reached the intern's Slack app. The icon is stored either way.
    /// </summary>
    public readonly partial struct InternIconUploadResponseSlackOutcome : global::System.IEquatable<InternIconUploadResponseSlackOutcome>
    {
        /// <summary>
        ///
        /// </summary>
        public InternIconUploadResponseSlackOutcome(string value)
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
        public static InternIconUploadResponseSlackOutcome Applied { get; } = new("applied");

        /// <summary>
        ///
        /// </summary>
        public static InternIconUploadResponseSlackOutcome ConfigTokenRejected { get; } = new("config_token_rejected");

        /// <summary>
        ///
        /// </summary>
        public static InternIconUploadResponseSlackOutcome NoIcon { get; } = new("no_icon");

        /// <summary>
        ///
        /// </summary>
        public static InternIconUploadResponseSlackOutcome RateLimited { get; } = new("rate_limited");

        /// <summary>
        ///
        /// </summary>
        public static InternIconUploadResponseSlackOutcome SlackAppMissing { get; } = new("slack_app_missing");

        /// <summary>
        ///
        /// </summary>
        public static InternIconUploadResponseSlackOutcome SlackRejected { get; } = new("slack_rejected");

        /// <summary>
        ///
        /// </summary>
        public static InternIconUploadResponseSlackOutcome SlackUnavailable { get; } = new("slack_unavailable");

        /// <summary>
        ///
        /// </summary>
        public static InternIconUploadResponseSlackOutcome StorageUnavailable { get; } = new("storage_unavailable");
        /// <summary>
        ///
        /// </summary>
        public static InternIconUploadResponseSlackOutcome FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "applied" => Applied,
                "config_token_rejected" => ConfigTokenRejected,
                "no_icon" => NoIcon,
                "rate_limited" => RateLimited,
                "slack_app_missing" => SlackAppMissing,
                "slack_rejected" => SlackRejected,
                "slack_unavailable" => SlackUnavailable,
                "storage_unavailable" => StorageUnavailable,
                _ => new InternIconUploadResponseSlackOutcome(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "applied" => true,
            "config_token_rejected" => true,
            "no_icon" => true,
            "rate_limited" => true,
            "slack_app_missing" => true,
            "slack_rejected" => true,
            "slack_unavailable" => true,
            "storage_unavailable" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(InternIconUploadResponseSlackOutcome other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is InternIconUploadResponseSlackOutcome other && Equals(other);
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
        public static bool operator ==(InternIconUploadResponseSlackOutcome left, InternIconUploadResponseSlackOutcome right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(InternIconUploadResponseSlackOutcome left, InternIconUploadResponseSlackOutcome right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class InternIconUploadResponseSlackOutcomeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InternIconUploadResponseSlackOutcome value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InternIconUploadResponseSlackOutcome? ToEnum(string value)
        {
            return InternIconUploadResponseSlackOutcome.FromValue(value);
        }
    }
}