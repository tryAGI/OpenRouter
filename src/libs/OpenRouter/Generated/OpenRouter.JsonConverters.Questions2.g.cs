#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace OpenRouter.JsonConverters
{
    /// <inheritdoc />
    public class Questions2JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::OpenRouter.Questions2>
    {
        /// <inheritdoc />
        public override global::OpenRouter.Questions2 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1RequestQuestionsDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1RequestQuestionsDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1RequestQuestionsDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::OpenRouter.DecisionsNoulQuestion? noul = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.Noul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsNoulQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsNoulQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsNoulQuestion)}");
                noul = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1PredicateQuestion? predicate = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.Predicate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1PredicateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1PredicateQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1PredicateQuestion)}");
                predicate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsChoiceQuestion? choice = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.Choice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsChoiceQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsChoiceQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsChoiceQuestion)}");
                choice = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsScoreQuestion? score = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.Score)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsScoreQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsScoreQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsScoreQuestion)}");
                score = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsBoxQuestion? box = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.Box)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsBoxQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsBoxQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsBoxQuestion)}");
                box = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsMultiChoiceQuestion? multiChoice = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.MultiChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsMultiChoiceQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsMultiChoiceQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsMultiChoiceQuestion)}");
                multiChoice = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractTextQuestion? extractText = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.ExtractText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractTextQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractTextQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractTextQuestion)}");
                extractText = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractNumberQuestion? extractNumber = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.ExtractNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractNumberQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractNumberQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractNumberQuestion)}");
                extractNumber = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractDateQuestion? extractDate = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.ExtractDate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDateQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractDateQuestion)}");
                extractDate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractTimeQuestion? extractTime = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.ExtractTime)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractTimeQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractTimeQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractTimeQuestion)}");
                extractTime = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractDatetimeQuestion? extractDatetime = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.ExtractDatetime)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDatetimeQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDatetimeQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractDatetimeQuestion)}");
                extractDatetime = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractDurationQuestion? extractDuration = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.ExtractDuration)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDurationQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDurationQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractDurationQuestion)}");
                extractDuration = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractEstimateQuestion? extractEstimate = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.ExtractEstimate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractEstimateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractEstimateQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractEstimateQuestion)}");
                extractEstimate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1MultiExtractTextQuestion? multiExtractText = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.MultiExtractText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractTextQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractTextQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1MultiExtractTextQuestion)}");
                multiExtractText = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1MultiExtractNumberQuestion? multiExtractNumber = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.MultiExtractNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractNumberQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractNumberQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1MultiExtractNumberQuestion)}");
                multiExtractNumber = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1MultiExtractDateQuestion? multiExtractDate = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.MultiExtractDate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractDateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractDateQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1MultiExtractDateQuestion)}");
                multiExtractDate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::OpenRouter.DecisionsV1ExtractForecastQuestion? extractForecast = default;
            if (discriminator?.Type == global::OpenRouter.DecisionsV1RequestQuestionsDiscriminatorType.ExtractForecast)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractForecastQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractForecastQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::OpenRouter.DecisionsV1ExtractForecastQuestion)}");
                extractForecast = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::OpenRouter.Questions2(
                discriminator?.Type,
                noul,

                predicate,

                choice,

                score,

                box,

                multiChoice,

                extractText,

                extractNumber,

                extractDate,

                extractTime,

                extractDatetime,

                extractDuration,

                extractEstimate,

                multiExtractText,

                multiExtractNumber,

                multiExtractDate,

                extractForecast
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::OpenRouter.Questions2 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsNoul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsNoulQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsNoulQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsNoulQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickNoul(), typeInfo);
            }
            else if (value.IsPredicate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1PredicateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1PredicateQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1PredicateQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickPredicate(), typeInfo);
            }
            else if (value.IsChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsChoiceQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsChoiceQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsChoiceQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChoice(), typeInfo);
            }
            else if (value.IsScore)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsScoreQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsScoreQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsScoreQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickScore(), typeInfo);
            }
            else if (value.IsBox)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsBoxQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsBoxQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsBoxQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBox(), typeInfo);
            }
            else if (value.IsMultiChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsMultiChoiceQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsMultiChoiceQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsMultiChoiceQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMultiChoice(), typeInfo);
            }
            else if (value.IsExtractText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractTextQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractTextQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractTextQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractText(), typeInfo);
            }
            else if (value.IsExtractNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractNumberQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractNumberQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractNumberQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractNumber(), typeInfo);
            }
            else if (value.IsExtractDate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDateQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractDateQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractDate(), typeInfo);
            }
            else if (value.IsExtractTime)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractTimeQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractTimeQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractTimeQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractTime(), typeInfo);
            }
            else if (value.IsExtractDatetime)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDatetimeQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDatetimeQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractDatetimeQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractDatetime(), typeInfo);
            }
            else if (value.IsExtractDuration)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractDurationQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractDurationQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractDurationQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractDuration(), typeInfo);
            }
            else if (value.IsExtractEstimate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractEstimateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractEstimateQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractEstimateQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractEstimate(), typeInfo);
            }
            else if (value.IsMultiExtractText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractTextQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractTextQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1MultiExtractTextQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMultiExtractText(), typeInfo);
            }
            else if (value.IsMultiExtractNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractNumberQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractNumberQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1MultiExtractNumberQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMultiExtractNumber(), typeInfo);
            }
            else if (value.IsMultiExtractDate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1MultiExtractDateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1MultiExtractDateQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1MultiExtractDateQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMultiExtractDate(), typeInfo);
            }
            else if (value.IsExtractForecast)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.DecisionsV1ExtractForecastQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.DecisionsV1ExtractForecastQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.DecisionsV1ExtractForecastQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExtractForecast(), typeInfo);
            }
        }
    }
}