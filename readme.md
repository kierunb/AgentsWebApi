---
title: Agents Web API
description: A .NET 11 AI assistant API and streaming console client built with Microsoft Agent Framework and AG-UI.
---

## Overview

Agents Web API is a sample application for hosting tool-enabled AI agents with
Microsoft Agent Framework and ASP.NET Core. The `assistant` uses an Azure OpenAI
model and is available through OpenAI Responses and AG-UI HTTP transports. A
separate console application connects over AG-UI to provide an interactive,
streaming chat experience.

The solution contains two projects:

- [AgentsWebApi](./AgentsWebApi/AgentsWebApi.csproj) hosts the `assistant` agent,
  a writer-editor workflow, their tools, HTTP endpoints, and development
  interfaces.
- [AGUIClientConsoleApp](./AGUIClientConsoleApp/AGUIClientConsoleApp.csproj) is an
  HTTP client with a terminal chat interface. It does not reference the API project.

## Features

- Streaming assistant replies in the console, with a waiting indicator and
  separate rendering for text, tool calls, tool results, and errors
- Client-side, in-memory conversation history sent with each chat request
- Built-in assistant tools for reading the server's current local time, adding
  two numbers, and returning sample weather for a supplied location
- A `WriterEditorWorkflow` agent that runs a writer followed by an editor to
  produce and revise a story
- Console commands: `/help`, `/new` to reset conversation history, `/clear` to
  redraw the screen without losing history, and `/exit` or `/quit` to close
- Cancellation of the current response with Ctrl+C
- AG-UI access at `/agui/assistant`, with a configurable console endpoint supplied
  as the first command-line argument
- An agent-specific OpenAI Responses endpoint, plus general OpenAI Responses and
  Conversations routes available in development
- Development interfaces: Agent Framework DevUI at `/devui`, Scalar API reference
  at `/scalar`, and an OpenAPI document at `/openapi/v1.json`
- A sample `POST /api/sample` endpoint with DataAnnotations request validation
  and automatic discovery of endpoint classes implementing
  [IEndpoint](./AgentsWebApi/Endpoints/IEndpoint.cs)
- Startup validation of the required Azure OpenAI endpoint, API key, and model
  configuration

The weather tool returns a fixed sample response, not live weather data.
Console conversation history lasts only for the current process.

## Technologies and libraries

### API and agent

- .NET 11 and C#, with ASP.NET Core minimal APIs, dependency injection, typed
  configuration, and DataAnnotations validation
- Microsoft Agent Framework, including `Microsoft.Agents.AI.OpenAI` for the
  chat-client agent and function-tool integration
- `Microsoft.Agents.AI.Hosting.AspNetCore` and
  `Microsoft.Agents.AI.Hosting.AGUI.AspNetCore` for HTTP transports
- `Microsoft.Extensions.AI` for shared chat-client, message, streaming, and
  function-tool abstractions
- The OpenAI .NET SDK for model access, using an Azure endpoint override in
  [ChatClientFactories](./AgentsWebApi/Services/ChatClientFactories.cs)
- `Microsoft.Agents.AI.DevUI` for the development agent interface
- `Microsoft.AspNetCore.OpenApi` and `Scalar.AspNetCore` for API documentation

### Console client

- .NET 11 and `HttpClient` for communication with the API
- `AGUI.Client` for AG-UI streaming through `AGUIChatClient`
- `Spectre.Console` for terminal panels, colors, status indicators, and tool-event
  rendering

### Service defaults and additional dependencies

The API startup configures OpenTelemetry logging, tracing, and metrics. It exports
to OTLP when `OTEL_EXPORTER_OTLP_ENDPOINT` is set. It also registers a self
health check and configures standard HTTP resilience handlers. Health-check routes
are not currently mapped. The repository includes a Hybrid Cache registration
helper and CORS setup helper, but neither is enabled in the startup pipeline.

The API also references `Microsoft.Agents.AI.DurableTask`,
`Microsoft.Agents.AI.Foundry`, and `Microsoft.Agents.AI.Harness`, which are not
wired into the current application. Agent Framework Workflows is used by the
writer-editor workflow. Some Agent Framework hosting and DevUI dependencies use
preview releases.

## Configuration notes

Supply `AzureOpenAI:Endpoint`, `AzureOpenAI:ApiKey`, and `AzureOpenAI:Model` through
the API project's user-secrets or the environment variables
`AzureOpenAI__Endpoint`, `AzureOpenAI__ApiKey`, and `AzureOpenAI__Model`.
Do not commit API keys.

The current [API startup](./AgentsWebApi/Program.cs) explicitly selects the
`gpt-chat-latest` deployment, overriding the configured model value. The
`AzureOpenAI:Model` setting is still required by startup validation.

## Run locally

From the repository root, build the solution:

```powershell
dotnet build .\AgentsWebApi.slnx
```

Set the three Azure OpenAI values using the API project's user-secrets or the
environment variables listed above. Then start the API with its HTTPS development
profile:

```powershell
dotnet run --project .\AgentsWebApi\AgentsWebApi.csproj --launch-profile https
```

The profile listens at `https://localhost:7147` and `http://localhost:5027`. In a
second terminal, start the interactive console client:

```powershell
dotnet run --project .\AGUIClientConsoleApp\AGUIClientConsoleApp.csproj
```

The client defaults to `https://localhost:7147/agui/assistant`. To use another
AG-UI endpoint, pass its URL after `--`. In Development, the API provides DevUI at
`/devui`, Scalar at `/scalar`, and OpenAPI at `/openapi/v1.json`. The sample
endpoint can be smoke-tested while the server is running:

Run standalone Aspire Dashboard in a container for monitoring:

```powershell
docker run --rm -it -p 18888:18888 -p 4317:18889 -p 4318:18890 -d --name aspire-dashboard `
    mcr.microsoft.com/aspire/dashboard:latest
```

## References

- [Minimal API versioning](https://milanjovanovic.tech/blog/api-versioning-in-aspnetcore)
- [Combining API versioning with OpenAPI in .NET 10 applications](https://devblogs.microsoft.com/dotnet/api-versioning-in-dotnet-10-applications/)
- [Hybrid Cache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid?view=aspnetcore-10.0)
- [Proactive configuration validation in .NET](https://medium.com/@yegor-sychev/proactive-configuration-validation-in-net-preventing-errors-before-they-happen-31b94929f559)
- [Building a RAG system in .NET](https://milanjovanovic.tech/blog/rag-system-dotnet)
- [ASP.NET Core Web API skill](https://github.com/dotnet/skills/blob/main/plugins/dotnet-aspnetcore/skills/dotnet-webapi/SKILL.md)
- [Microsoft OpenTelemetry distribution for .NET](https://github.com/microsoft/opentelemetry-distro-dotnet)
- [AG-UI in .NET](https://devblogs.microsoft.com/dotnet/ag-ui-dotnet-sdk/)