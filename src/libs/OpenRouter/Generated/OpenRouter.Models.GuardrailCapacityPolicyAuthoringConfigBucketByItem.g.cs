
#nullable enable

namespace OpenRouter
{

    /// <summary>
    ///
    /// </summary>
    public readonly partial struct GuardrailCapacityPolicyAuthoringConfigBucketByItem : global::System.IEquatable<GuardrailCapacityPolicyAuthoringConfigBucketByItem>
    {
        /// <summary>
        ///
        /// </summary>
        public GuardrailCapacityPolicyAuthoringConfigBucketByItem(string value)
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
        public static GuardrailCapacityPolicyAuthoringConfigBucketByItem ApiKey { get; } = new("api_key");

        /// <summary>
        ///
        /// </summary>
        public static GuardrailCapacityPolicyAuthoringConfigBucketByItem Member { get; } = new("member");

        /// <summary>
        ///
        /// </summary>
        public static GuardrailCapacityPolicyAuthoringConfigBucketByItem Model { get; } = new("model");

        /// <summary>
        ///
        /// </summary>
        public static GuardrailCapacityPolicyAuthoringConfigBucketByItem Workspace { get; } = new("workspace");
        /// <summary>
        ///
        /// </summary>
        public static GuardrailCapacityPolicyAuthoringConfigBucketByItem FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "api_key" => ApiKey,
                "member" => Member,
                "model" => Model,
                "workspace" => Workspace,
                _ => new GuardrailCapacityPolicyAuthoringConfigBucketByItem(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "api_key" => true,
            "member" => true,
            "model" => true,
            "workspace" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(GuardrailCapacityPolicyAuthoringConfigBucketByItem other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is GuardrailCapacityPolicyAuthoringConfigBucketByItem other && Equals(other);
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
        public static bool operator ==(GuardrailCapacityPolicyAuthoringConfigBucketByItem left, GuardrailCapacityPolicyAuthoringConfigBucketByItem right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(GuardrailCapacityPolicyAuthoringConfigBucketByItem left, GuardrailCapacityPolicyAuthoringConfigBucketByItem right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GuardrailCapacityPolicyAuthoringConfigBucketByItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GuardrailCapacityPolicyAuthoringConfigBucketByItem value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GuardrailCapacityPolicyAuthoringConfigBucketByItem? ToEnum(string value)
        {
            return GuardrailCapacityPolicyAuthoringConfigBucketByItem.FromValue(value);
        }
    }
}