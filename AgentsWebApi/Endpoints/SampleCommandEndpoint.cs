using AgentsWebApi.Commands;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using Wolverine;

namespace AgentsWebApi.Endpoints;

public sealed class SampleCommandEndpoint : IEndpoint
{
    public sealed record Request(
        Guid OriginatorId,
        [Required][MinLength(3)] string Title,
        [Required][MinLength(3)] string Description
    );

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/sample-command", Handle);
    }

    private static async Task<Ok<SampleCommandResponse>> Handle(
        Request request,
        IMessageBus messageBus,
        CancellationToken cancellationToken
    )
    {
        var command = new SampleCommandRequest(
            request.OriginatorId,
            request.Title,
            request.Description
        );
        var response = await messageBus.InvokeAsync<SampleCommandResponse>(
            command,
            cancellationToken
        );

        return TypedResults.Ok(response);
    }
}