#nullable enable

namespace OpenRouter.JsonConverters
{
    /// <inheritdoc />
    public sealed class ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnitNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit?>
    {
        /// <inheritdoc />
        public override global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnitExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnit? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::OpenRouter.ModelInputModalityV2Variant4SupportedInputsMaxContentSizeBytesUnitExtensions.ToValueString(value.Value));
            }
        }
    }
}
