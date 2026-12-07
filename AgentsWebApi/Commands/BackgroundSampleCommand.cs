namespace AgentsWebApi.Commands;

public sealed record BackgroundSampleCommand(
    Guid CommandId,
    Guid OriginatorId,
    string Title,
    string Description
);

public sealed partial class BackgroundSampleCommandHandler(
    ILogger<BackgroundSampleCommandHandler> logger
)
{
    public async Task HandleAsync(
        BackgroundSampleCommand command,
        CancellationToken cancellationToken
    )
    {
        LogProcessingBackgroundCommand(
            logger,
            command.CommandId,
            command.OriginatorId,
            command.Title,
            command.Description
        );

        await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);

        LogBackgroundCommandProcessed(logger, command.CommandId);
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Processing background command {CommandId}: {OriginatorId}, {Title}, {Description}"
    )]
    private static partial void LogProcessingBackgroundCommand(
        ILogger logger,
        Guid commandId,
        Guid originatorId,
        string title,
        string description
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Background command {CommandId} processed"
    )]
    private static partial void LogBackgroundCommandProcessed(ILogger logger, Guid commandId);
}