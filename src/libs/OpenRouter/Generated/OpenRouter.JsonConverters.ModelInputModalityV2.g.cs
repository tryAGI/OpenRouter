#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace OpenRouter.JsonConverters
{
    /// <inheritdoc />
    public class ModelInputModalityV2JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::OpenRouter.ModelInputModalityV2>
    {
        /// <inheritdoc />
        public override global::OpenRouter.ModelInputModalityV2 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();
            var __jsonProps = new global::System.Collections.Generic.HashSet<string>();
            if (__jsonDocument.RootElement.ValueKind == global::System.Text.Json.JsonValueKind.Object)
            {
                foreach (var __jsonProp in __jsonDocument.RootElement.EnumerateObject())
                {
                    __jsonProps.Add(__jsonProp.Name);
                    if (__jsonProp.Value.ValueKind == global::System.Text.Json.JsonValueKind.Object)
                    {
                        foreach (var __nestedJsonProp in __jsonProp.Value.EnumerateObject())
                        {
                            __jsonProps.Add(__jsonProp.Name + "." + __nestedJsonProp.Name);
                        }
                    }

                }
            }

            var __score0 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score0++;
            if (__jsonProps.Contains("supported_inputs")) __score0++;
            if (__jsonProps.Contains("supported_inputs.max_context_length")) __score0++;
            if (__jsonProps.Contains("supported_inputs.max_prompt_length")) __score0++;
            if (__jsonProps.Contains("type")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score1++;
            if (__jsonProps.Contains("supported_inputs")) __score1++;
            if (__jsonProps.Contains("supported_inputs.aspect_ratio")) __score1++;
            if (__jsonProps.Contains("supported_inputs.detail_levels")) __score1++;
            if (__jsonProps.Contains("supported_inputs.formats")) __score1++;
            if (__jsonProps.Contains("supported_inputs.max_content_size_bytes")) __score1++;
            if (__jsonProps.Contains("supported_inputs.max_pixels")) __score1++;
            if (__jsonProps.Contains("supported_inputs.max_total_content_size_bytes")) __score1++;
            if (__jsonProps.Contains("supported_inputs.references")) __score1++;
            if (__jsonProps.Contains("supported_inputs.role")) __score1++;
            if (__jsonProps.Contains("supported_inputs.side_length")) __score1++;
            if (__jsonProps.Contains("supported_inputs.sources")) __score1++;
            if (__jsonProps.Contains("type")) __score1++;
            var __score2 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score2++;
            if (__jsonProps.Contains("supported_inputs")) __score2++;
            if (__jsonProps.Contains("supported_inputs.formats")) __score2++;
            if (__jsonProps.Contains("supported_inputs.max_content_size_bytes")) __score2++;
            if (__jsonProps.Contains("supported_inputs.max_duration_seconds")) __score2++;
            if (__jsonProps.Contains("supported_inputs.sources")) __score2++;
            if (__jsonProps.Contains("type")) __score2++;
            var __score3 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score3++;
            if (__jsonProps.Contains("supported_inputs")) __score3++;
            if (__jsonProps.Contains("supported_inputs.formats")) __score3++;
            if (__jsonProps.Contains("supported_inputs.max_content_size_bytes")) __score3++;
            if (__jsonProps.Contains("supported_inputs.max_duration_seconds")) __score3++;
            if (__jsonProps.Contains("supported_inputs.sources")) __score3++;
            if (__jsonProps.Contains("type")) __score3++;
            var __score4 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score4++;
            if (__jsonProps.Contains("supported_inputs")) __score4++;
            if (__jsonProps.Contains("supported_inputs.formats")) __score4++;
            if (__jsonProps.Contains("supported_inputs.max_content_size_bytes")) __score4++;
            if (__jsonProps.Contains("supported_inputs.references")) __score4++;
            if (__jsonProps.Contains("supported_inputs.sources")) __score4++;
            if (__jsonProps.Contains("type")) __score4++;
            var __score5 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score5++;
            if (__jsonProps.Contains("supported_inputs")) __score5++;
            if (__jsonProps.Contains("supported_inputs.assets")) __score5++;
            if (__jsonProps.Contains("supported_inputs.media_parts")) __score5++;
            if (__jsonProps.Contains("supported_inputs.state")) __score5++;
            if (__jsonProps.Contains("type")) __score5++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }
            if (__score2 > __bestScore) { __bestScore = __score2; __bestIndex = 2; }
            if (__score3 > __bestScore) { __bestScore = __score3; __bestIndex = 3; }
            if (__score4 > __bestScore) { __bestScore = __score4; __bestIndex = 4; }
            if (__score5 > __bestScore) { __bestScore = __score5; __bestIndex = 5; }

            global::OpenRouter.ModelInputModalityV2Variant1? modelInputModalityV2Variant1 = default;
            global::OpenRouter.ModelInputModalityV2Variant2? modelInputModalityV2Variant2 = default;
            global::OpenRouter.ModelInputModalityV2Variant3? modelInputModalityV2Variant3 = default;
            global::OpenRouter.ModelInputModalityV2Variant4? modelInputModalityV2Variant4 = default;
            global::OpenRouter.ModelInputModalityV2Variant5? modelInputModalityV2Variant5 = default;
            global::OpenRouter.ModelInputModalityV2Variant6? modelInputModalityV2Variant6 = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant1> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant1).Name}");
                        modelInputModalityV2Variant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 1)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant2> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant2).Name}");
                        modelInputModalityV2Variant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 2)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant3> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant3).Name}");
                        modelInputModalityV2Variant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 3)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant4> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant4).Name}");
                        modelInputModalityV2Variant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 4)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant5> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant5).Name}");
                        modelInputModalityV2Variant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 5)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant6> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant6).Name}");
                        modelInputModalityV2Variant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
            }

            if (modelInputModalityV2Variant1 == null && modelInputModalityV2Variant2 == null && modelInputModalityV2Variant3 == null && modelInputModalityV2Variant4 == null && modelInputModalityV2Variant5 == null && modelInputModalityV2Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant1> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant1).Name}");
                    modelInputModalityV2Variant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (modelInputModalityV2Variant1 == null && modelInputModalityV2Variant2 == null && modelInputModalityV2Variant3 == null && modelInputModalityV2Variant4 == null && modelInputModalityV2Variant5 == null && modelInputModalityV2Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant2> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant2).Name}");
                    modelInputModalityV2Variant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (modelInputModalityV2Variant1 == null && modelInputModalityV2Variant2 == null && modelInputModalityV2Variant3 == null && modelInputModalityV2Variant4 == null && modelInputModalityV2Variant5 == null && modelInputModalityV2Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant3> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant3).Name}");
                    modelInputModalityV2Variant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (modelInputModalityV2Variant1 == null && modelInputModalityV2Variant2 == null && modelInputModalityV2Variant3 == null && modelInputModalityV2Variant4 == null && modelInputModalityV2Variant5 == null && modelInputModalityV2Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant4> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant4).Name}");
                    modelInputModalityV2Variant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (modelInputModalityV2Variant1 == null && modelInputModalityV2Variant2 == null && modelInputModalityV2Variant3 == null && modelInputModalityV2Variant4 == null && modelInputModalityV2Variant5 == null && modelInputModalityV2Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant5> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant5).Name}");
                    modelInputModalityV2Variant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (modelInputModalityV2Variant1 == null && modelInputModalityV2Variant2 == null && modelInputModalityV2Variant3 == null && modelInputModalityV2Variant4 == null && modelInputModalityV2Variant5 == null && modelInputModalityV2Variant6 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant6> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant6).Name}");
                    modelInputModalityV2Variant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            var __value = new global::OpenRouter.ModelInputModalityV2(
                modelInputModalityV2Variant1,

                modelInputModalityV2Variant2,

                modelInputModalityV2Variant3,

                modelInputModalityV2Variant4,

                modelInputModalityV2Variant5,

                modelInputModalityV2Variant6
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::OpenRouter.ModelInputModalityV2 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsModelInputModalityV2Variant1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelInputModalityV2Variant1(), typeInfo);
            }
            else if (value.IsModelInputModalityV2Variant2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelInputModalityV2Variant2(), typeInfo);
            }
            else if (value.IsModelInputModalityV2Variant3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant3?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant3).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelInputModalityV2Variant3(), typeInfo);
            }
            else if (value.IsModelInputModalityV2Variant4)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant4?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant4).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelInputModalityV2Variant4(), typeInfo);
            }
            else if (value.IsModelInputModalityV2Variant5)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant5?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant5).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelInputModalityV2Variant5(), typeInfo);
            }
            else if (value.IsModelInputModalityV2Variant6)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelInputModalityV2Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelInputModalityV2Variant6?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelInputModalityV2Variant6).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelInputModalityV2Variant6(), typeInfo);
            }
        }
    }
}