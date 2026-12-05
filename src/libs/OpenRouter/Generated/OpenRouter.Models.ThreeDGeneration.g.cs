
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreeDGeneration
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AllOfJsonConverter<global::OpenRouter.PercentileStats, object>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.AllOf<global::OpenRouter.PercentileStats, object> Latency { get; set; }

        /// <summary>
        /// Total 3D generation rows that qualify for the endpoint performance rollup in the window, not all accepted 3D jobs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_count")]
        public int? RequestCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("throughput")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.AllOfJsonConverter<global::OpenRouter.PercentileStats, object>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.AllOf<global::OpenRouter.PercentileStats, object> Throughput { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreeDGeneration" /> class.
        /// </summary>
        /// <param name="latency"></param>
        /// <param name="throughput"></param>
        /// <param name="requestCount">
        /// Total 3D generation rows that qualify for the endpoint performance rollup in the window, not all accepted 3D jobs.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreeDGeneration(
            global::OpenRouter.AllOf<global::OpenRouter.PercentileStats, object> latency,
            global::OpenRouter.AllOf<global::OpenRouter.PercentileStats, object> throughput,
            int? requestCount)
        {
            this.Latency = latency;
            this.RequestCount = requestCount;
            this.Throughput = throughput;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreeDGeneration" /> class.
        /// </summary>
        public ThreeDGeneration()
        {
        }

    }
}