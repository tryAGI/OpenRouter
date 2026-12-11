
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Example: {"deleted":true,"propagation_seconds":300}
    /// </summary>
    public sealed partial class DeleteKeysResponse
    {
        /// <summary>
        /// Confirmation that the API key was deleted<br/>
        /// Example: true
        /// </summary>
        /// <default>true</default>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted")]
        public bool Deleted { get; set; } = true;

        /// <summary>
        /// Requests using the deleted key may still succeed for up to this many seconds while the change propagates during normal operation.<br/>
        /// Example: 300
        /// </summary>
        /// <example>300</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("propagation_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double PropagationSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteKeysResponse" /> class.
        /// </summary>
        /// <param name="propagationSeconds">
        /// Requests using the deleted key may still succeed for up to this many seconds while the change propagates during normal operation.<br/>
        /// Example: 300
        /// </param>
        /// <param name="deleted">
        /// Confirmation that the API key was deleted<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteKeysResponse(
            double propagationSeconds,
            bool deleted = true)
        {
            this.Deleted = deleted;
            this.PropagationSeconds = propagationSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteKeysResponse" /> class.
        /// </summary>
        public DeleteKeysResponse()
        {
        }

        /// <summary>
        /// Creates a new <see cref="DeleteKeysResponse"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static DeleteKeysResponse FromPropagationSeconds(double propagationSeconds)
        {
            return new DeleteKeysResponse
            {
                PropagationSeconds = propagationSeconds,
            };
        }

    }
}