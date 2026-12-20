
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// Filter to models with zero data retention endpoints. "true" includes Safety Retention endpoints, which may keep safety-flagged prompts for abuse monitoring; "strict" excludes them. Combined with `region`, a single endpoint must be both ZDR and in that region.<br/>
    /// Example: true
    /// </summary>
    public readonly partial struct GetModelsZdr : global::System.IEquatable<GetModelsZdr>
    {
        /// <summary>
        ///
        /// </summary>
        public GetModelsZdr(string value)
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
        public static GetModelsZdr Strict { get; } = new("strict");

        /// <summary>
        ///
        /// </summary>
        public static GetModelsZdr True { get; } = new("true");
        /// <summary>
        ///
        /// </summary>
        public static GetModelsZdr FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "strict" => Strict,
                "true" => True,
                _ => new GetModelsZdr(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "strict" => true,
            "true" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(GetModelsZdr other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is GetModelsZdr other && Equals(other);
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
        public static bool operator ==(GetModelsZdr left, GetModelsZdr right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(GetModelsZdr left, GetModelsZdr right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetModelsZdrExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelsZdr value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelsZdr? ToEnum(string value)
        {
            return GetModelsZdr.FromValue(value);
        }
    }
}