using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace AgentsWebApi.Workflows;

public static class WriterEditorWorkflow
{
    public const string Name = "WriterEditorWorkflow";

    public static Workflow Create(IChatClient chatClient)
    {
        var writerAgent = chatClient.AsAIAgent(
            name: "WriterAgent",
            instructions: """
                You are a creative writing assistant who crafts vivid, 
                well-structured stories with compelling characters based on user prompts, 
                and formats them after writing.
            """
        );

        var editorAgent = chatClient.AsAIAgent(
            name: "EditorAgent",
            instructions: """
                You are an editor who improves a writer’s draft by providing 4–8 concise recommendations and 
                a fully revised Markdown document, focusing on clarity, coherence, accuracy, and alignment.
            """
        );

        return AgentWorkflowBuilder.BuildSequential(
            workflowName: Name,
            agents: [writerAgent, editorAgent]
        );
    }
}
