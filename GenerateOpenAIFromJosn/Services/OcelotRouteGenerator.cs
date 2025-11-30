using System.Text.Json;
using GenerateOpenAIFromJosn.Models;

namespace GenerateOpenAIFromJosn.Services;

public class OcelotRouteGenerator
{
    private static readonly string[] HttpMethods = ["get", "post", "put", "delete", "patch", "head", "options"];

    public OcelotConfiguration GenerateFromOpenApi(
        string openApiJson,
        string swaggerKey,
        string host,
        int port,
        string downstreamScheme = "http",
        string? baseUrl = null)
    {
        using var document = JsonDocument.Parse(openApiJson);
        var root = document.RootElement;

        var routes = new List<OcelotRoute>();

        if (root.TryGetProperty("paths", out var paths))
        {
            foreach (var path in paths.EnumerateObject())
            {
                var pathTemplate = path.Name;

                foreach (var method in path.Value.EnumerateObject())
                {
                    if (HttpMethods.Contains(method.Name.ToLower()))
                    {
                        routes.Add(CreateRoute(
                            pathTemplate,
                            method.Name.ToUpper(),
                            swaggerKey,
                            host,
                            port,
                            downstreamScheme));
                    }
                }
            }
        }

        return new OcelotConfiguration
        {
            Routes = routes,
            GlobalConfiguration = new GlobalConfiguration
            {
                BaseUrl = baseUrl ?? $"{downstreamScheme}://{host}:{port}"
            }
        };
    }

    private static OcelotRoute CreateRoute(
        string path,
        string httpMethod,
        string swaggerKey,
        string host,
        int port,
        string downstreamScheme)
    {
        return new OcelotRoute
        {
            UpstreamPathTemplate = path,
            UpstreamHttpMethod = [httpMethod],
            DownstreamPathTemplate = path,
            DownstreamScheme = downstreamScheme,
            DownstreamHostAndPorts =
            [
                new DownstreamHostAndPort
                {
                    Host = host,
                    Port = port
                }
            ],
            SwaggerKey = swaggerKey
        };
    }
}
