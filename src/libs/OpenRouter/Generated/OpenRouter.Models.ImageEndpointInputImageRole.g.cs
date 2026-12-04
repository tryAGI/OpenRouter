
#nullable enable

namespace OpenRouter
{

    /// <summary>
    /// How this endpoint uses input_references: edit transforms the input image; reference guides a new generation.<br/>
    /// Example: edit
    /// </summary>
    public readonly partial struct ImageEndpointInputImageRole : global::System.IEquatable<ImageEndpointInputImageRole>
    {
        /// <summary>
        ///
        /// </summary>
        public ImageEndpointInputImageRole(string value)
        {
            Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        ///
        /// </summary>
        public string Value { get; }
        /// <summary>
        /// edit transforms the input image; reference guides a new generation.
        /// </summary>
        public static ImageEndpointInputImageRole Edit { get; } = new("edit");

        /// <summary>
        /// edit transforms the input image; reference guides a new generation.
        /// </summary>
        public static ImageEndpointInputImageRole Reference { get; } = new("reference");
        /// <summary>
        ///
        /// </summary>
        public static ImageEndpointInputImageRole FromValue(string value)
        {
            value = value ?? throw new global::System.ArgumentNullException(nameof(value));

            return value switch
            {
                "edit" => Edit,
                "reference" => Reference,
                _ => new ImageEndpointInputImageRole(value),
            };
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsKnown => Value switch
        {
            "edit" => true,
            "reference" => true,
            _ => false,
        };

        /// <summary>
        ///
        /// </summary>
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ImageEndpointInputImageRole other)
        {
            return string.Equals(Value, other.Value, global::System.StringComparison.Ordinal);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ImageEndpointInputImageRole other && Equals(other);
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
        public static bool operator ==(ImageEndpointInputImageRole left, ImageEndpointInputImageRole right) => left.Equals(right);

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ImageEndpointInputImageRole left, ImageEndpointInputImageRole right) => !left.Equals(right);
    }


    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImageEndpointInputImageRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImageEndpointInputImageRole value)
        {
            return value.Value ?? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null);
        }

        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImageEndpointInputImageRole? ToEnum(string value)
        {
            return ImageEndpointInputImageRole.FromValue(value);
        }
    }
}