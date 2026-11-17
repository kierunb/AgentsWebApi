using AgentsWebApi.Configuration;
using AgentsWebApi.Extensions;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace AgentsWebApi.Services;

#pragma warning disable OPENAI001

/// <summary>Factories that create <see cref="IChatClient"/> instances for specific providers.</summary>
public static class ChatClientFactories
{
    public static IChatClient AzureOpenAI(
        AzureOpenAISettings settings,
        string? deploymentName = null
    )
    {
        var client = new OpenAIClient(
            // enable for dev only
            //new BearerTokenPolicy(new DefaultAzureCredential(), "https://ai.azure.com/.default"),
            new ApiKeyCredential(settings.ApiKey),
            new OpenAIClientOptions { Endpoint = new Uri(settings.Endpoint) }
        );

        return client
            .GetChatClient(deploymentName ?? settings.Model)
            .AsIChatClient()
            .AsBuilder()
            .UseOpenTelemetry(
                sourceName: ObservabilitySource.SourceName,
                configure: (cfg) => cfg.EnableSensitiveData = true
            )
            .Build();
    }

    public static IChatClient OpenAI(string apiKey, string model)
    {
        var client = new OpenAIClient(new ApiKeyCredential(apiKey));
        return client.GetChatClient(model).AsIChatClient();
    }
}
