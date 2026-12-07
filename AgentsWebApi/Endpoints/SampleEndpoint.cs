using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;

namespace AgentsWebApi.Endpoints;

public sealed partial class SampleEndpoint : IEndpoint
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
        LogHandlingSampleRequest(logger, request.Name);
        return TypedResults.Ok(
            new SampleResponse($"Hello from the sample endpoint, {request.Name}!")
        );
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Handling SampleRequest: {Name}")]
    private static partial void LogHandlingSampleRequest(ILogger logger, string name);
}
