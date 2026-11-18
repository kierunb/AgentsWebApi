using AgentsWebApi.Commands;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using Wolverine;

namespace AgentsWebApi.Endpoints;

public sealed class BackgroundSampleCommandEndpoint : IEndpoint
{
    public sealed record Request(
        Guid OriginatorId,
        [Required][MinLength(3)] string Title,
        [Required][MinLength(3)] string Description
    );

    public sealed record Response(Guid CommandId, string Status);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/sample-background-command", Handle);
    }

    private static async Task<Accepted<Response>> Handle(
        Request request,
        IMessageBus messageBus
    )
    {
        var commandId = Guid.NewGuid();
        var command = new BackgroundSampleCommand(
            commandId,
            request.OriginatorId,
            request.Title,
            request.Description
        );

        await messageBus.SendAsync(command);

        return TypedResults.Accepted<Response>(
            (string?)null,
            new Response(commandId, "Scheduled")
        );
    }
}