
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Usage and cost information for the speech generation. Present once `status` is `completed` when available.<br/>
    /// Example: {"cost":0.0005,"input_characters":38,"is_byok":false}
    /// </summary>
    public sealed partial class SpeechGenerationUsage
    {
        /// <summary>
        /// The cost of the speech generation in USD.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost")]
        public double? Cost { get; set; }

        /// <summary>
        /// The number of input characters synthesized.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_characters")]
        public int? InputCharacters { get; set; }

        /// <summary>
        /// Whether the request was made using a Bring Your Own Key configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_byok")]
        public bool? IsByok { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechGenerationUsage" /> class.
        /// </summary>
        /// <param name="cost">
        /// The cost of the speech generation in USD.
        /// </param>
        /// <param name="inputCharacters">
        /// The number of input characters synthesized.
        /// </param>
        /// <param name="isByok">
        /// Whether the request was made using a Bring Your Own Key configuration.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechGenerationUsage(
            double? cost,
            int? inputCharacters,
            bool? isByok)
        {
            this.Cost = cost;
            this.InputCharacters = inputCharacters;
            this.IsByok = isByok;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechGenerationUsage" /> class.
        /// </summary>
        public SpeechGenerationUsage()
        {
        }

    }
}