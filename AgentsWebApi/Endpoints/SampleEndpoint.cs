using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;

namespace AgentsWebApi.Endpoints;

public sealed class SampleEndpoint : IEndpoint
{
    public sealed record SampleRequest([Required][MinLength(3)] string Name);

    public sealed record SampleResponse(string Message);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/sample", Handle);
    }

    private static async Task<Results<Ok<SampleResponse>, NotFound>> Handle(
        SampleRequest request,
        ILogger<SampleEndpoint> logger,
        CancellationToken cancellationToken
    )
    {
        logger.LogInformation("Handling SampleRequest: {Name}", request.Name);
        return TypedResults.Ok(
            new SampleResponse($"Hello from the sample endpoint, {request.Name}!")
        );
    }
}
