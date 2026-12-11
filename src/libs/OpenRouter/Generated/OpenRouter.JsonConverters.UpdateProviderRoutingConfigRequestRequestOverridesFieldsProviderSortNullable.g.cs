#nullable enable

namespace OpenRouter.JsonConverters
{
    /// <inheritdoc />
    public sealed class UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSortNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSort?>
    {
        /// <inheritdoc />
        public override global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSort? Read(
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
                        return global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSortExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSort?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSort? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::OpenRouter.UpdateProviderRoutingConfigRequestRequestOverridesFieldsProviderSortExtensions.ToValueString(value.Value));
            }
        }
    }
}
