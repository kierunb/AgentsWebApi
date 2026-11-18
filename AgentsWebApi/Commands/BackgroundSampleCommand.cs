namespace AgentsWebApi.Commands;

public sealed record BackgroundSampleCommand(
    Guid CommandId,
    Guid OriginatorId,
    string Title,
    string Description
);

public sealed class BackgroundSampleCommandHandler(
    ILogger<BackgroundSampleCommandHandler> logger
)
{
    public async Task HandleAsync(
        BackgroundSampleCommand command,
        CancellationToken cancellationToken
    )
    {
        logger.LogInformation(
            "Processing background command {CommandId}: {OriginatorId}, {Title}, {Description}",
            command.CommandId,
            command.OriginatorId,
            command.Title,
            command.Description
        );

        await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);

        logger.LogInformation("Background command {CommandId} processed", command.CommandId);
    }
}