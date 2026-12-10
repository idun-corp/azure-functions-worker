using Microsoft.AspNetCore.Http.Metadata;

namespace AzureFunctions.Worker.Extensions.AspNetCore.Internal;

/// <summary>
/// The media types a function accepts, hidden from routing so the check runs inside the function pipeline.
/// </summary>
/// <param name="Accepts">Accepts metadata of the function's MVC action</param>
internal sealed record FunctionAcceptsMetadata(IAcceptsMetadata Accepts);
