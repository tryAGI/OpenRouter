#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace OpenRouter.JsonConverters
{
    /// <inheritdoc />
    public class ModelOutputModalityV2JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::OpenRouter.ModelOutputModalityV2>
    {
        /// <inheritdoc />
        public override global::OpenRouter.ModelOutputModalityV2 Read(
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
            if (__jsonProps.Contains("max_length")) __score0++;
            if (__jsonProps.Contains("max_length.unit")) __score0++;
            if (__jsonProps.Contains("max_length.value")) __score0++;
            if (__jsonProps.Contains("passthrough_parameters")) __score0++;
            if (__jsonProps.Contains("streaming")) __score0++;
            if (__jsonProps.Contains("supported_parameters")) __score0++;
            if (__jsonProps.Contains("type")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score1++;
            if (__jsonProps.Contains("streaming")) __score1++;
            if (__jsonProps.Contains("supported_parameters")) __score1++;
            if (__jsonProps.Contains("type")) __score1++;
            var __score2 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score2++;
            if (__jsonProps.Contains("streaming")) __score2++;
            if (__jsonProps.Contains("supported_parameters")) __score2++;
            if (__jsonProps.Contains("type")) __score2++;
            var __score3 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score3++;
            if (__jsonProps.Contains("streaming")) __score3++;
            if (__jsonProps.Contains("supported_parameters")) __score3++;
            if (__jsonProps.Contains("type")) __score3++;
            var __score4 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score4++;
            if (__jsonProps.Contains("streaming")) __score4++;
            if (__jsonProps.Contains("supported_parameters")) __score4++;
            if (__jsonProps.Contains("type")) __score4++;
            var __score5 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score5++;
            if (__jsonProps.Contains("supported_parameters")) __score5++;
            if (__jsonProps.Contains("type")) __score5++;
            var __score6 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score6++;
            if (__jsonProps.Contains("supported_parameters")) __score6++;
            if (__jsonProps.Contains("type")) __score6++;
            var __score7 = 0;
            if (__jsonProps.Contains("max_choice_options")) __score7++;
            if (__jsonProps.Contains("max_score_levels")) __score7++;
            if (__jsonProps.Contains("passthrough_parameters")) __score7++;
            if (__jsonProps.Contains("supported_parameters")) __score7++;
            if (__jsonProps.Contains("type")) __score7++;
            var __score8 = 0;
            if (__jsonProps.Contains("passthrough_parameters")) __score8++;
            if (__jsonProps.Contains("streaming")) __score8++;
            if (__jsonProps.Contains("supported_parameters")) __score8++;
            if (__jsonProps.Contains("type")) __score8++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }
            if (__score2 > __bestScore) { __bestScore = __score2; __bestIndex = 2; }
            if (__score3 > __bestScore) { __bestScore = __score3; __bestIndex = 3; }
            if (__score4 > __bestScore) { __bestScore = __score4; __bestIndex = 4; }
            if (__score5 > __bestScore) { __bestScore = __score5; __bestIndex = 5; }
            if (__score6 > __bestScore) { __bestScore = __score6; __bestIndex = 6; }
            if (__score7 > __bestScore) { __bestScore = __score7; __bestIndex = 7; }
            if (__score8 > __bestScore) { __bestScore = __score8; __bestIndex = 8; }

            global::OpenRouter.ModelOutputModalityV2Variant1? modelOutputModalityV2Variant1 = default;
            global::OpenRouter.ModelOutputModalityV2Variant2? modelOutputModalityV2Variant2 = default;
            global::OpenRouter.ModelOutputModalityV2Variant3? modelOutputModalityV2Variant3 = default;
            global::OpenRouter.ModelOutputModalityV2Variant4? modelOutputModalityV2Variant4 = default;
            global::OpenRouter.ModelOutputModalityV2Variant5? modelOutputModalityV2Variant5 = default;
            global::OpenRouter.ModelOutputModalityV2Variant6? modelOutputModalityV2Variant6 = default;
            global::OpenRouter.ModelOutputModalityV2Variant7? modelOutputModalityV2Variant7 = default;
            global::OpenRouter.ModelOutputModalityV2Variant8? modelOutputModalityV2Variant8 = default;
            global::OpenRouter.ModelOutputModalityV2Variant9? modelOutputModalityV2Variant9 = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant1> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant1).Name}");
                        modelOutputModalityV2Variant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant2> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant2).Name}");
                        modelOutputModalityV2Variant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant3> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant3).Name}");
                        modelOutputModalityV2Variant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant4> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant4).Name}");
                        modelOutputModalityV2Variant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant5> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant5).Name}");
                        modelOutputModalityV2Variant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant6> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant6).Name}");
                        modelOutputModalityV2Variant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                else if (__bestIndex == 6)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant7> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant7).Name}");
                        modelOutputModalityV2Variant7 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                else if (__bestIndex == 7)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant8> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant8).Name}");
                        modelOutputModalityV2Variant8 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                else if (__bestIndex == 8)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant9), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant9> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant9).Name}");
                        modelOutputModalityV2Variant9 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (modelOutputModalityV2Variant1 == null && modelOutputModalityV2Variant2 == null && modelOutputModalityV2Variant3 == null && modelOutputModalityV2Variant4 == null && modelOutputModalityV2Variant5 == null && modelOutputModalityV2Variant6 == null && modelOutputModalityV2Variant7 == null && modelOutputModalityV2Variant8 == null && modelOutputModalityV2Variant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant1> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant1).Name}");
                    modelOutputModalityV2Variant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (modelOutputModalityV2Variant1 == null && modelOutputModalityV2Variant2 == null && modelOutputModalityV2Variant3 == null && modelOutputModalityV2Variant4 == null && modelOutputModalityV2Variant5 == null && modelOutputModalityV2Variant6 == null && modelOutputModalityV2Variant7 == null && modelOutputModalityV2Variant8 == null && modelOutputModalityV2Variant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant2> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant2).Name}");
                    modelOutputModalityV2Variant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (modelOutputModalityV2Variant1 == null && modelOutputModalityV2Variant2 == null && modelOutputModalityV2Variant3 == null && modelOutputModalityV2Variant4 == null && modelOutputModalityV2Variant5 == null && modelOutputModalityV2Variant6 == null && modelOutputModalityV2Variant7 == null && modelOutputModalityV2Variant8 == null && modelOutputModalityV2Variant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant3> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant3).Name}");
                    modelOutputModalityV2Variant3 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (modelOutputModalityV2Variant1 == null && modelOutputModalityV2Variant2 == null && modelOutputModalityV2Variant3 == null && modelOutputModalityV2Variant4 == null && modelOutputModalityV2Variant5 == null && modelOutputModalityV2Variant6 == null && modelOutputModalityV2Variant7 == null && modelOutputModalityV2Variant8 == null && modelOutputModalityV2Variant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant4> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant4).Name}");
                    modelOutputModalityV2Variant4 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (modelOutputModalityV2Variant1 == null && modelOutputModalityV2Variant2 == null && modelOutputModalityV2Variant3 == null && modelOutputModalityV2Variant4 == null && modelOutputModalityV2Variant5 == null && modelOutputModalityV2Variant6 == null && modelOutputModalityV2Variant7 == null && modelOutputModalityV2Variant8 == null && modelOutputModalityV2Variant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant5> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant5).Name}");
                    modelOutputModalityV2Variant5 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (modelOutputModalityV2Variant1 == null && modelOutputModalityV2Variant2 == null && modelOutputModalityV2Variant3 == null && modelOutputModalityV2Variant4 == null && modelOutputModalityV2Variant5 == null && modelOutputModalityV2Variant6 == null && modelOutputModalityV2Variant7 == null && modelOutputModalityV2Variant8 == null && modelOutputModalityV2Variant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant6> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant6).Name}");
                    modelOutputModalityV2Variant6 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (modelOutputModalityV2Variant1 == null && modelOutputModalityV2Variant2 == null && modelOutputModalityV2Variant3 == null && modelOutputModalityV2Variant4 == null && modelOutputModalityV2Variant5 == null && modelOutputModalityV2Variant6 == null && modelOutputModalityV2Variant7 == null && modelOutputModalityV2Variant8 == null && modelOutputModalityV2Variant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant7> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant7).Name}");
                    modelOutputModalityV2Variant7 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (modelOutputModalityV2Variant1 == null && modelOutputModalityV2Variant2 == null && modelOutputModalityV2Variant3 == null && modelOutputModalityV2Variant4 == null && modelOutputModalityV2Variant5 == null && modelOutputModalityV2Variant6 == null && modelOutputModalityV2Variant7 == null && modelOutputModalityV2Variant8 == null && modelOutputModalityV2Variant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant8> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant8).Name}");
                    modelOutputModalityV2Variant8 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            if (modelOutputModalityV2Variant1 == null && modelOutputModalityV2Variant2 == null && modelOutputModalityV2Variant3 == null && modelOutputModalityV2Variant4 == null && modelOutputModalityV2Variant5 == null && modelOutputModalityV2Variant6 == null && modelOutputModalityV2Variant7 == null && modelOutputModalityV2Variant8 == null && modelOutputModalityV2Variant9 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant9), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant9> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant9).Name}");
                    modelOutputModalityV2Variant9 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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

            var __value = new global::OpenRouter.ModelOutputModalityV2(
                modelOutputModalityV2Variant1,

                modelOutputModalityV2Variant2,

                modelOutputModalityV2Variant3,

                modelOutputModalityV2Variant4,

                modelOutputModalityV2Variant5,

                modelOutputModalityV2Variant6,

                modelOutputModalityV2Variant7,

                modelOutputModalityV2Variant8,

                modelOutputModalityV2Variant9
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::OpenRouter.ModelOutputModalityV2 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsModelOutputModalityV2Variant1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOutputModalityV2Variant1(), typeInfo);
            }
            else if (value.IsModelOutputModalityV2Variant2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOutputModalityV2Variant2(), typeInfo);
            }
            else if (value.IsModelOutputModalityV2Variant3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant3?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant3).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOutputModalityV2Variant3(), typeInfo);
            }
            else if (value.IsModelOutputModalityV2Variant4)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant4?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant4).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOutputModalityV2Variant4(), typeInfo);
            }
            else if (value.IsModelOutputModalityV2Variant5)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant5?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant5).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOutputModalityV2Variant5(), typeInfo);
            }
            else if (value.IsModelOutputModalityV2Variant6)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant6?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant6).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOutputModalityV2Variant6(), typeInfo);
            }
            else if (value.IsModelOutputModalityV2Variant7)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant7?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant7).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOutputModalityV2Variant7(), typeInfo);
            }
            else if (value.IsModelOutputModalityV2Variant8)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant8), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant8?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant8).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOutputModalityV2Variant8(), typeInfo);
            }
            else if (value.IsModelOutputModalityV2Variant9)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::OpenRouter.ModelOutputModalityV2Variant9), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::OpenRouter.ModelOutputModalityV2Variant9?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::OpenRouter.ModelOutputModalityV2Variant9).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOutputModalityV2Variant9(), typeInfo);
            }
        }
    }
}