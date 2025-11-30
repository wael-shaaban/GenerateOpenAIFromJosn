using System.Text.Json;
using System.Text.Json.Serialization;

namespace GenerateOpenAIFromJosn.Converters;

/// <summary>
/// Converts JSON object or string to string automatically.
/// Allows frontend to send either a JSON object or a stringified JSON.
/// </summary>
public class JsonObjectToStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            // Already a string, return as-is
            return reader.GetString();
        }
        else if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.StartArray)
        {
            // It's a JSON object/array, convert to string
            using var doc = JsonDocument.ParseValue(ref reader);
            return doc.RootElement.GetRawText();
        }
        else if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        throw new JsonException($"Unexpected token type: {reader.TokenType}");
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}
