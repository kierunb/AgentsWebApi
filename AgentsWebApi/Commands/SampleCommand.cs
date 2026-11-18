namespace AgentsWebApi.Commands;


public record SampleCommandRequest(Guid OriginatorId, string Title, string Description);
public record SampleCommandResponse(Guid CommandId, string Status);
public class SampleCommandHandler(ILogger<SampleCommandHandler> logger)
{
    public async Task<SampleCommandResponse> HandleAsync(SampleCommandRequest request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Handling SampleCommandRequest: {OriginatorId}, {Title}, {Description}", request.OriginatorId, request.Title, request.Description);
        // Simulate some processing
        await Task.Delay(500, cancellationToken);
        var commandId = Guid.NewGuid();
        var status = "Processed";
        logger.LogInformation("SampleCommandRequest processed: {CommandId}, {Status}", commandId, status);
        return new SampleCommandResponse(commandId, status);
    }
}
