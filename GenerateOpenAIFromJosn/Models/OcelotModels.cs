using System.Text.Json.Serialization;
using GenerateOpenAIFromJosn.Converters;

namespace GenerateOpenAIFromJosn.Models;

public class OcelotGeneratorRequest
{
    public string SwaggerKey { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 80;
    public string DownstreamScheme { get; set; } = "http";

    [JsonConverter(typeof(JsonObjectToStringConverter))]
    public string OpenApiSpec { get; set; } = string.Empty;

    public string? BaseUrl { get; set; }  // Optional: for GlobalConfiguration
}

public class OcelotConfiguration
{
    public List<OcelotRoute> Routes { get; set; } = [];
    public GlobalConfiguration GlobalConfiguration { get; set; } = new();
}

public class GlobalConfiguration
{
    public string BaseUrl { get; set; } = string.Empty;
}

public class OcelotRoute
{
    public string UpstreamPathTemplate { get; set; } = string.Empty;
    public List<string> UpstreamHttpMethod { get; set; } = [];
    public string DownstreamPathTemplate { get; set; } = string.Empty;
    public string DownstreamScheme { get; set; } = "http";
    public List<DownstreamHostAndPort> DownstreamHostAndPorts { get; set; } = [];
    public string SwaggerKey { get; set; } = string.Empty;
}

public class DownstreamHostAndPort
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 80;
}
