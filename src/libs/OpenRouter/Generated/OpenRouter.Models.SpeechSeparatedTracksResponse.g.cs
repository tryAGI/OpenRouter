
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// JSON response for a request with `separate_tracks`: one entry per separated track.<br/>
    /// Example: {"tracks":[{"audio":"SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjYw","description":"all speech","media_type":"audio/mpeg","type":"speaker"}]}
    /// </summary>
    public sealed partial class SpeechSeparatedTracksResponse
    {
        /// <summary>
        /// The separated tracks in provider order (up to six). Each carries base64 `audio`, or `url` and `expires_at` when `output_delivery` is `url` and a signed URL could be issued.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tracks")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.SpeechAudioTrack, global::OpenRouter.SpeechAudioTrackUrl>> Tracks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechSeparatedTracksResponse" /> class.
        /// </summary>
        /// <param name="tracks">
        /// The separated tracks in provider order (up to six). Each carries base64 `audio`, or `url` and `expires_at` when `output_delivery` is `url` and a signed URL could be issued.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechSeparatedTracksResponse(
            global::System.Collections.Generic.IList<global::OpenRouter.AnyOf<global::OpenRouter.SpeechAudioTrack, global::OpenRouter.SpeechAudioTrackUrl>> tracks)
        {
            this.Tracks = tracks ?? throw new global::System.ArgumentNullException(nameof(tracks));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechSeparatedTracksResponse" /> class.
        /// </summary>
        public SpeechSeparatedTracksResponse()
        {
        }

    }
}