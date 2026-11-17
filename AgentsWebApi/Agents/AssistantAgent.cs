using AgentsWebApi.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgentsWebApi.Agents;

public static class AssistantAgent
{
    public const string Name = "Assistant";

    public static AIAgent Create(IChatClient chatClient) =>
        new ChatClientAgent(
            chatClient,
            new ChatClientAgentOptions
            {
                Name = Name,
                Description = "A helpful assistant agent.",
                ChatOptions = new ChatOptions
                {
                    Tools =
                    [
                        AIFunctionFactory.Create(BasicTools.GetCurrentTime),
                        AIFunctionFactory.Create(BasicTools.GetWeather),
                        AIFunctionFactory.Create(BasicTools.Add),
                    ],
                },
            }
        );
}
