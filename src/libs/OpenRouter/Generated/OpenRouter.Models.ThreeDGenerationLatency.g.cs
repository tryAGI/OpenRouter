
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Latency percentiles in milliseconds for this workload. Image and video report end-to-end generation time. 3D measures time from job admission to artifact storage, excluding download. Realtime reports time to first audio. Other workloads report time to first token or result.
    /// </summary>
    public sealed partial class ThreeDGenerationLatency
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}