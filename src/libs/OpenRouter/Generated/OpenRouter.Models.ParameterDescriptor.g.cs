
#nullable enable

namespace OpenRouter
{
    /// <summary>
    /// A request parameter descriptor: `type` is range, integer, boolean, enum, array, object or unknown, with the constraint fields of that type.
    /// </summary>
    public sealed partial class ParameterDescriptor
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.OneOfJsonConverter<string, double?, bool?>))]
        public global::OpenRouter.OneOf<string, double?, bool?>? Default { get; set; }

        /// <summary>
        /// A request parameter descriptor: `type` is range, integer, boolean, enum, array, object or unknown, with the constraint fields of that type.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::OpenRouter.ParameterDescriptor? Items { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max")]
        public double? Max { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_items")]
        public int? MaxItems { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min")]
        public double? Min { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("properties")]
        public global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor>? Properties { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ParameterDescriptorTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ParameterDescriptorType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ParameterDescriptorUnitJsonConverter))]
        public global::OpenRouter.ParameterDescriptorUnit? Unit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("values")]
        public global::System.Collections.Generic.IList<global::OpenRouter.OneOf<string, double?>>? Values { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ParameterDescriptor" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="default"></param>
        /// <param name="items">
        /// A request parameter descriptor: `type` is range, integer, boolean, enum, array, object or unknown, with the constraint fields of that type.
        /// </param>
        /// <param name="max"></param>
        /// <param name="maxItems"></param>
        /// <param name="min"></param>
        /// <param name="properties"></param>
        /// <param name="unit"></param>
        /// <param name="values"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ParameterDescriptor(
            global::OpenRouter.ParameterDescriptorType type,
            global::OpenRouter.OneOf<string, double?, bool?>? @default,
            global::OpenRouter.ParameterDescriptor? items,
            double? max,
            int? maxItems,
            double? min,
            global::System.Collections.Generic.Dictionary<string, global::OpenRouter.ParameterDescriptor>? properties,
            global::OpenRouter.ParameterDescriptorUnit? unit,
            global::System.Collections.Generic.IList<global::OpenRouter.OneOf<string, double?>>? values)
        {
            this.Default = @default;
            this.Items = items;
            this.Max = max;
            this.MaxItems = maxItems;
            this.Min = min;
            this.Properties = properties;
            this.Type = type;
            this.Unit = unit;
            this.Values = values;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ParameterDescriptor" /> class.
        /// </summary>
        public ParameterDescriptor()
        {
        }

    }
}