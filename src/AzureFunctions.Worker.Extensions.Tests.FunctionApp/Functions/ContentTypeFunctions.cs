using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace AzureFunctions.Worker.Extensions.Tests.FunctionApp.Functions;

/// <summary>
/// A function whose endpoint carries IAcceptsMetadata, as [Consumes] or a JsonPatchDocument parameter adds.
/// </summary>
public class ContentTypeFunctions
{
    [Function($"{nameof(ContentTypeFunctions)}-{nameof(ConsumesJson)}")]
    [Consumes("application/json")]
    public Task<IActionResult> ConsumesJson(
        [HttpTrigger("POST", Route = "consumes/json")] HttpRequest request,
        [FromBody] Payload payload)
    {
        return Task.FromResult<IActionResult>(new OkObjectResult(new { Status = "ok", payload }));
    }

    [Function($"{nameof(ContentTypeFunctions)}-{nameof(PatchJsonPatch)}")]
    [Consumes("application/json-patch+json")]
    public Task<IActionResult> PatchJsonPatch(
        [HttpTrigger("PATCH", Route = "consumes/json-patch")] HttpRequest request,
        [FromBody] object operations)
    {
        return Task.FromResult<IActionResult>(new OkObjectResult(new { Status = "ok" }));
    }

    public sealed record Payload(string Name);
}
