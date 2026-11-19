namespace AgentsWebApi.Commands;


public record SampleCommandRequest(Guid OriginatorId, string Title, string Description);
public record SampleCommandResponse(Guid CommandId, string Status);
public partial class SampleCommandHandler(ILogger<SampleCommandHandler> logger)
{
    public async Task<SampleCommandResponse> HandleAsync(SampleCommandRequest request, CancellationToken cancellationToken)
    {
        LogHandlingSampleCommandRequest(
            logger,
            request.OriginatorId,
            request.Title,
            request.Description
        );
        // Simulate some processing
        await Task.Delay(500, cancellationToken);
        var commandId = Guid.NewGuid();
        var status = "Processed";
        LogSampleCommandRequestProcessed(logger, commandId, status);
        return new SampleCommandResponse(commandId, status);
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Handling SampleCommandRequest: {OriginatorId}, {Title}, {Description}"
    )]
    private static partial void LogHandlingSampleCommandRequest(
        ILogger logger,
        Guid originatorId,
        string title,
        string description
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "SampleCommandRequest processed: {CommandId}, {Status}"
    )]
    private static partial void LogSampleCommandRequestProcessed(
        ILogger logger,
        Guid commandId,
        string status
    );
}
