---
description: Repository-specific build commands, architecture, and implementation conventions.
---

# Copilot instructions

## Build and run

Both projects target `net11.0`; use the .NET 11 SDK. Run commands from the solution root.

```powershell
dotnet build .\AgentsWebApi.slnx
```

Before starting the API, supply `AzureOpenAI:Endpoint`, `AzureOpenAI:ApiKey`, and
`AzureOpenAI:Model` through the Web API project's user-secrets or the environment
variables `AzureOpenAI__Endpoint`, `AzureOpenAI__ApiKey`, and `AzureOpenAI__Model`.
[AzureOpenAISettings](../AgentsWebApi/Configuration/AzureOpenAISettings.cs) requires
all three values and validates them at startup. The API currently passes
`gpt-chat-latest` as an explicit deployment name, overriding the configured `Model`
in [ChatClientFactories](../AgentsWebApi/Services/ChatClientFactories.cs).

Start the API with its HTTPS development profile:

```powershell
dotnet run --project .\AgentsWebApi\AgentsWebApi.csproj --launch-profile https
```

In another terminal, start the interactive client:

```powershell
dotnet run --project .\AGUIClientConsoleApp\AGUIClientConsoleApp.csproj
```

The HTTPS profile listens on `https://localhost:7147` and `http://localhost:5027`.
The console defaults to `https://localhost:7147/agui/assistant`; pass another
AG-UI URL after `--` to override it.

To smoke-test one API endpoint with the server running:

```powershell
Invoke-RestMethod -Method Post -Uri 'https://localhost:7147/api/sample' -ContentType 'application/json' -Body '{"name":"Copilot"}'
```

The response's `message` should be `Hello from the sample endpoint, Copilot!`.

## Architecture

* [AgentsWebApi](../AgentsWebApi/AgentsWebApi.csproj) is an ASP.NET Core minimal API
  hosting Microsoft Agent Framework. Its [Program.cs](../AgentsWebApi/Program.cs)
  is the composition root: bind options, register API services and a keyed
  `IChatClient`, create the `assistant` agent, then map HTTP transports.
* [ChatClientFactories](../AgentsWebApi/Services/ChatClientFactories.cs) adapts the
  OpenAI SDK client to `Microsoft.Extensions.AI.IChatClient`, including an Azure
  endpoint override. [AssistantAgent](../AgentsWebApi/Agents/AssistantAgent.cs)
  creates a `ChatClientAgent` with local function tools. The same registered agent
  is exposed through OpenAI Responses and AG-UI at `/agui/assistant`.
* [AGUIClientConsoleApp](../AGUIClientConsoleApp/AGUIClientConsoleApp.csproj) is a
  separate executable that communicates over HTTP using `AGUI.Client`, not a
  project reference to the API. [ChatApp](../AGUIClientConsoleApp/ChatApp.cs)
  renders streaming text and tool events with Spectre.Console and sends its
  in-memory message history with each request.
* OpenAPI at `/openapi/v1.json`, Scalar at `/scalar`, DevUI at `/devui`, and the
  general OpenAI Responses/Conversations mappings are development-only.
  The agent-specific Responses mapping and AG-UI mapping are outside that guard.

## Key conventions

* Add API endpoints as concrete implementations of
  [IEndpoint](../AgentsWebApi/Endpoints/IEndpoint.cs).
  [MapEndpoints](../AgentsWebApi/Extensions/EndpointExtensions.cs) discovers them
  in the API assembly and instantiates them with `Activator.CreateInstance`.
  Keep endpoint constructors parameterless; inject request services into handlers.
* Follow [SampleEndpoint](../AgentsWebApi/Endpoints/SampleEndpoint.cs) for nested
  request/response records and DataAnnotations validation. Validation is enabled
  centrally by [AddWebApiServices](../AgentsWebApi/Extensions/WebApiExtensions.cs).
* Add model-callable functions in [Tools](../AgentsWebApi/Tools/BasicTools.cs),
  describe functions and parameters with `Description` attributes, and register
  each function with `AIFunctionFactory.Create` in the agent's `ChatOptions.Tools`.
* Builder and endpoint helpers use C# extension blocks. Caching, CORS, and
  observability helpers are opt-in: wire their service registration and any
  required middleware or endpoint mapping into startup before relying on them.
* Keep the server's AG-UI route and the console's default URL aligned when changing
  transport paths. In the console, `/new` resets conversation history, `/clear`
  only redraws the display, and Ctrl+C cancels the current response.
