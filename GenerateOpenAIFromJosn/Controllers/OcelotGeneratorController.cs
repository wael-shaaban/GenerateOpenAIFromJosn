using System.Text.Json;
using GenerateOpenAIFromJosn.Models;
using GenerateOpenAIFromJosn.Services;
using Microsoft.AspNetCore.Mvc;

namespace GenerateOpenAIFromJosn.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OcelotGeneratorController : ControllerBase
{
    /// <summary>
    /// Generate Ocelot routes from OpenAPI JSON specification
    /// </summary>
    [HttpPost("generate")]
    [Consumes("application/json")]
    [Produces("application/json")]
    public ActionResult<OcelotConfiguration> GenerateRoutes([FromBody] OcelotGeneratorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SwaggerKey))
            return BadRequest(new { error = "SwaggerKey is required" });

        if (string.IsNullOrWhiteSpace(request.Host))
            return BadRequest(new { error = "Host is required" });

        if (request.Port <= 0)
            return BadRequest(new { error = "Port must be greater than 0" });

        if (string.IsNullOrWhiteSpace(request.OpenApiSpec))
            return BadRequest(new { error = "OpenApiSpec is required" });

        try
        {
            var generator = new OcelotRouteGenerator();
            var ocelotConfig = generator.GenerateFromOpenApi(
                request.OpenApiSpec,
                request.SwaggerKey,
                request.Host,
                request.Port,
                request.DownstreamScheme,
                request.BaseUrl);

            return Ok(ocelotConfig);
        }
        catch (JsonException ex)
        {
            return BadRequest(new { error = "Invalid OpenAPI JSON format", details = ex.Message });
        }
    }
}
