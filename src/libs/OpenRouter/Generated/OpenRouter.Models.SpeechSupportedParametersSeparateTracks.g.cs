
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Present when the endpoint accepts `separate_tracks` (split one audio clip into speech, sound effect and music tracks). Absent: track separation is not supported.
    /// </summary>
    public sealed partial class SpeechSupportedParametersSeparateTracks
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}