using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AzureFunctions.Worker.Extensions.AspNetCore.Internal;

/// <summary>
/// Patches generated API descriptions to fix return
/// type of HTTP triggered functions with multiple outputs
/// </summary>
/// <param name="modelMetadataProvider">Model Metadata Provider</param>
/// <param name="functionMetadataProvider">Function Metadata Provider</param>
internal class FunctionApiDescriptionProvider(
    IModelMetadataProvider modelMetadataProvider,
    AspNetCoreFunctionMetadataProvider functionMetadataProvider)
    : IApiDescriptionProvider
{
    public int Order => 0;

    public void OnProvidersExecuted(ApiDescriptionProviderContext context)
    {
        foreach (var apiDescription in context.Results)
        {
            var metadata = functionMetadataProvider
                .GetFunctionMetadata(apiDescription.ActionDescriptor.DisplayName!);

            if (metadata?.HttpResultDataType != null)
            {
                var returnType = UnwrapTask(metadata.TargetMethod.ReturnType);

                foreach (var responseType in apiDescription.SupportedResponseTypes)
                {
                    // only the type inferred from a multi-output return; a [ProducesResponseType] type is meant as written
                    if (responseType.Type == returnType && returnType != metadata.HttpResultDataType)
                    {
                        responseType.Type = metadata.HttpResultDataType;
                        responseType.ModelMetadata = modelMetadataProvider.GetMetadataForType(metadata.HttpResultDataType);
                    }
                }
            }
            else
            {
                foreach (var responseType in apiDescription.SupportedResponseTypes)
                {
                    if ((responseType.Type == typeof(void) || responseType.Type == typeof(Task) || responseType.Type == typeof(ValueTask)) &&
                        responseType.StatusCode == StatusCodes.Status200OK)
                    {
                        responseType.StatusCode = StatusCodes.Status204NoContent;
                    }
                }
            }
        }
    }

    public void OnProvidersExecuting(ApiDescriptionProviderContext context)
    {
        // this provider wont create api descriptions
    }

    private static Type UnwrapTask(Type type)
    {
        return type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(Task<>) || type.GetGenericTypeDefinition() == typeof(ValueTask<>))
            ? type.GetGenericArguments()[0]
            : type;
    }
}
