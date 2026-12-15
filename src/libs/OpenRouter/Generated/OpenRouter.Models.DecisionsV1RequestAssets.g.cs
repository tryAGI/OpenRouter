
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// Assets keyed by reference string. Value questions read images and PDFs from here. Write a reference wherever the asset belongs in `state` or a question `instructions`; every asset must be referenced at least once. A value-only request with an empty or omitted `state` is the exception: its assets are read without a reference. `noul`, `choice`, `score` and `box` questions also receive the assets referenced in `state` or in their own `instructions` or `criteria`, and those assets must be PNG or JPEG; an asset referenced only by value questions can be a PDF. When value questions carry two or more assets, an object or array `state` cannot name an asset as a whole value (for example `{"receipt": "receipt_a"}`), because the extractor reads images by position and cannot map the key; that returns 400. Name it inside a string `state` or a question `instructions` instead.
    /// </summary>
    public sealed partial class DecisionsV1RequestAssets
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}