using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace AzureFunctions.Worker.Extensions.Tests.FunctionApp.Functions;

/// <summary>
/// HTTP functions whose API descriptions the tests read: what each one documents per status code.
/// </summary>
[ApiExplorerSettings(GroupName = "descriptions")]
public class ApiDescriptionFunctions
{
    [Function($"{nameof(ApiDescriptionFunctions)}-{nameof(TypedActionResult)}")]
    [ProducesResponseType(typeof(Payload), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Payload), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> TypedActionResult(
        [HttpTrigger("PUT", Route = "descriptions/typed")] HttpRequest request)
    {
        return Task.FromResult<IActionResult>(new OkObjectResult(new Payload()));
    }

    [Function($"{nameof(ApiDescriptionFunctions)}-{nameof(MultiOutput)}")]
    public Task<MultiOutputResult> MultiOutput(
        [HttpTrigger("POST", Route = "descriptions/multi-output")] HttpRequest request)
    {
        return Task.FromResult(new MultiOutputResult { HttpResult = new Payload() });
    }

    public class Payload
    {
        public string? Name { get; set; }
    }

    public class MultiOutputResult
    {
        [HttpResult]
        public required Payload HttpResult { get; set; }
    }
}
