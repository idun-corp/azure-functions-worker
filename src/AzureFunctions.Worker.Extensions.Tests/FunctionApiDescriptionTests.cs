using AzureFunctions.TestFramework.Core;
using AzureFunctions.Worker.Extensions.Tests.FunctionApp.Functions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;

namespace AzureFunctions.Worker.Extensions.Tests;

/// <summary>
/// The response types ApiExplorer, and so Swagger, documents for HTTP functions.
/// </summary>
public sealed class FunctionApiDescriptionTests : IAsyncLifetime
{
    private IFunctionsTestHost testHost = null!;

    public async Task InitializeAsync()
    {
        this.testHost = new FunctionsTestHostBuilder()
            .WithFunctionsAssembly(typeof(ApiDescriptionFunctions).Assembly)
            .WithHostApplicationBuilderFactory(Program.CreateApplicationBuilder)
            .Build();

        await this.testHost.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await this.testHost.DisposeAsync();
    }

    /// <summary>
    /// An IActionResult function keeps the body types its [ProducesResponseType] attributes name.
    /// </summary>
    [Fact]
    public void ActionResultFunction_KeepsDeclaredResponseTypes()
    {
        var responses = this.GetResponseTypes($"{nameof(ApiDescriptionFunctions)}-{nameof(ApiDescriptionFunctions.TypedActionResult)}");

        Assert.Equal(typeof(ApiDescriptionFunctions.Payload), responses[200]);
        Assert.Equal(typeof(ApiDescriptionFunctions.Payload), responses[201]);
        Assert.Equal(typeof(void), responses[404]);
    }

    /// <summary>
    /// A multi-output function documents its [HttpResult] property, not the output class.
    /// </summary>
    [Fact]
    public void MultiOutputFunction_DocumentsHttpResultProperty()
    {
        var responses = this.GetResponseTypes($"{nameof(ApiDescriptionFunctions)}-{nameof(ApiDescriptionFunctions.MultiOutput)}");

        Assert.Equal(typeof(ApiDescriptionFunctions.Payload), responses[200]);
    }

    private Dictionary<int, Type?> GetResponseTypes(string functionName)
    {
        return this.testHost.Services
            .GetRequiredService<IApiDescriptionGroupCollectionProvider>()
            .ApiDescriptionGroups.Items
            .SelectMany(group => group.Items)
            .Single(description => description.ActionDescriptor.DisplayName == functionName)
            .SupportedResponseTypes
            .ToDictionary(response => response.StatusCode, response => response.Type);
    }
}
