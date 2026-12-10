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

    public sealed record Payload(string Name);
}
