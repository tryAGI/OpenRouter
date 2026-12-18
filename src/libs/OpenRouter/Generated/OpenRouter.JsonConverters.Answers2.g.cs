#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace OpenRouter.JsonConverters
{
    /// <inheritdoc />
    public class Answers2JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::OpenRouter.Answers2>
    {
        /// <inheritdoc />
        public override global::OpenRouter.Answers2 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ResponseAnswersDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ResponseAnswersDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ResponseAnswersDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::OpenRouter.DecisionsNoulAnswer? noul = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.Noul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsNoulAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsNoulAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsNoulAnswer)}");
                noul = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsChoiceAnswer? choice = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.Choice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsChoiceAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsChoiceAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsChoiceAnswer)}");
                choice = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsScoreAnswer? score = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.Score)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsScoreAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsScoreAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsScoreAnswer)}");
                score = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsBoxAnswer? box = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.Box)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsBoxAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsBoxAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsBoxAnswer)}");
                box = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsMultiChoiceAnswer? multiChoice = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.MultiChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsMultiChoiceAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsMultiChoiceAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsMultiChoiceAnswer)}");
                multiChoice = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsRefusalAnswer? refusal = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.Refusal)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsRefusalAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsRefusalAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsRefusalAnswer)}");
                refusal = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractTextAnswer? extractText = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.ExtractText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractTextAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractTextAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractTextAnswer)}");
                extractText = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractNumberAnswer? extractNumber = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.ExtractNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractNumberAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractNumberAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractNumberAnswer)}");
                extractNumber = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractDateAnswer? extractDate = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.ExtractDate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDateAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDateAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractDateAnswer)}");
                extractDate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractTimeAnswer? extractTime = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.ExtractTime)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractTimeAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractTimeAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractTimeAnswer)}");
                extractTime = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractDatetimeAnswer? extractDatetime = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.ExtractDatetime)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDatetimeAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDatetimeAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractDatetimeAnswer)}");
                extractDatetime = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractDurationAnswer? extractDuration = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.ExtractDuration)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDurationAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDurationAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractDurationAnswer)}");
                extractDuration = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractEstimateAnswer? extractEstimate = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.ExtractEstimate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractEstimateAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractEstimateAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractEstimateAnswer)}");
                extractEstimate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractForecastAnswer? extractForecast = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.ExtractForecast)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractForecastAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractForecastAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractForecastAnswer)}");
                extractForecast = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1MultiExtractTextAnswer? multiExtractText = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.MultiExtractText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractTextAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractTextAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1MultiExtractTextAnswer)}");
                multiExtractText = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1MultiExtractNumberAnswer? multiExtractNumber = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.MultiExtractNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractNumberAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractNumberAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1MultiExtractNumberAnswer)}");
                multiExtractNumber = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1MultiExtractDateAnswer? multiExtractDate = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1ResponseAnswersDiscriminatorType.MultiExtractDate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractDateAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractDateAnswer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1MultiExtractDateAnswer)}");
                multiExtractDate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::OpenRouter.Answers2(
                discriminator?.Type,
                noul,

                choice,

                score,

                box,

                multiChoice,

                refusal,

                extractText,

                extractNumber,

                extractDate,

                extractTime,

                extractDatetime,

                extractDuration,

                extractEstimate,

                extractForecast,

                multiExtractText,

                multiExtractNumber,

                multiExtractDate
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::OpenRouter.Answers2 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsNoul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsNoulAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsNoulAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsNoulAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickNoul(), typeInfo);
            }
            else if (value.IsChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsChoiceAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsChoiceAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsChoiceAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChoice(), typeInfo);
            }
            else if (value.IsScore)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsScoreAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsScoreAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsScoreAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickScore(), typeInfo);
            }
            else if (value.IsBox)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsBoxAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsBoxAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsBoxAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBox(), typeInfo);
            }
            else if (value.IsMultiChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsMultiChoiceAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsMultiChoiceAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsMultiChoiceAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMultiChoice(), typeInfo);
            }
            else if (value.IsRefusal)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsRefusalAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsRefusalAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsRefusalAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRefusal(), typeInfo);
            }
            else if (value.IsExtractText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractTextAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractTextAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractTextAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractText(), typeInfo);
            }
            else if (value.IsExtractNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractNumberAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractNumberAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractNumberAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractNumber(), typeInfo);
            }
            else if (value.IsExtractDate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDateAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDateAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractDateAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractDate(), typeInfo);
            }
            else if (value.IsExtractTime)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractTimeAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractTimeAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractTimeAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractTime(), typeInfo);
            }
            else if (value.IsExtractDatetime)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDatetimeAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDatetimeAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractDatetimeAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractDatetime(), typeInfo);
            }
            else if (value.IsExtractDuration)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDurationAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDurationAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractDurationAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractDuration(), typeInfo);
            }
            else if (value.IsExtractEstimate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractEstimateAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractEstimateAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractEstimateAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractEstimate(), typeInfo);
            }
            else if (value.IsExtractForecast)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractForecastAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractForecastAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractForecastAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractForecast(), typeInfo);
            }
            else if (value.IsMultiExtractText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractTextAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractTextAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1MultiExtractTextAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMultiExtractText(), typeInfo);
            }
            else if (value.IsMultiExtractNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractNumberAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractNumberAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1MultiExtractNumberAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMultiExtractNumber(), typeInfo);
            }
            else if (value.IsMultiExtractDate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractDateAnswer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractDateAnswer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1MultiExtractDateAnswer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMultiExtractDate(), typeInfo);
            }
        }
    }
}