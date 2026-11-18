using AgentsWebApi.Agents;
using AgentsWebApi.Commands;
using AgentsWebApi.Configuration;
using AgentsWebApi.Extensions;
using AgentsWebApi.Services;
using AgentsWebApi.Workflows;
using JasperFx;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using Wolverine;

// todo:
// - add global exception handling middleware

var builder = WebApplication.CreateBuilder(args);

#region Bind and validate configuration

builder
    .Services.AddOptions<AzureOpenAISettings>()
    .Bind(builder.Configuration.GetSection(AzureOpenAISettings.ConfigurationSection))
    .ValidateDataAnnotations()
    .ValidateOnStart();

#endregion

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Add OpenAPI and validation services
builder.AddOpenApiServices();

// Resiliency, health checks, and observability services
builder.AddServiceDefaults();

#region MAF DevUI

builder.AddDevUI();
builder.Services.AddOpenAIResponses();
builder.Services.AddOpenAIConversations();

#endregion

const string modelDeploymentName = "gpt-chat-latest";
const string azureGptLunaChatClient = "azure-gpt-chat-latest";

#region Chat Clients

builder.Services.AddKeyedChatClient(
    serviceKey: azureGptLunaChatClient,
    sp =>
        ChatClientFactories.AzureOpenAI(
            sp.GetRequiredService<IOptions<AzureOpenAISettings>>().Value,
            deploymentName: modelDeploymentName
        )
);

#endregion

#region Agents and Workflows

var assistantAgent = builder.AddAIAgent(
    name: AssistantAgent.Name,
    (sp, _) =>
        AssistantAgent.Create(sp.GetRequiredKeyedService<IChatClient>(azureGptLunaChatClient))
);

builder
    .AddWorkflow(
        name: WriterEditorWorkflow.Name,
        (sp, _) =>
            WriterEditorWorkflow.Create(
                sp.GetRequiredKeyedService<IChatClient>(azureGptLunaChatClient)
            )
    )
    .AddAsAIAgent(includeWorkflowOutputsInResponse: true);

#endregion

builder.Host.UseWolverine(options =>
{
    options
        .PublishMessage<BackgroundSampleCommand>()
        .ToLocalQueue("background-sample-commands");
});

var app = builder.Build();

// HTTP request pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenAIResponses();
    app.MapOpenAIConversations();

    app.MapOpenApi();
    app.MapScalarApiReference(); // maps the Scalar API reference to '/scalar'

    app.MapDevUI(); // maps the DevUI to '/devui'
}

app.UseHttpsRedirection();

app.MapEndpoints();

//app.MapDefaultHealthChecks();
app.MapOpenAIResponses(assistantAgent);
app.MapAGUIServer(assistantAgent, "/agui/assistant");

await app.RunAsync();

//JasperFx built in diagnostics and utility tools
//return await app.RunJasperFxCommands(args);   
