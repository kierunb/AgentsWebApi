using Microsoft.Extensions.AI;
using Spectre.Console;
using System.Text;

namespace AGUIClientConsoleApp;

/// <summary>Interactive chat loop over the AG-UI protocol with a Copilot/Claude Code style terminal UI.</summary>
public sealed class ChatApp(IChatClient chatClient, string endpoint)
{
    private const string UserColor = "deepskyblue1";
    private const string AgentColor = "mediumpurple1";
    private const string ToolColor = "grey";

    private readonly List<ChatMessage> _history = [];

    public async Task RunAsync()
    {
        RenderHeader();

        while (true)
        {
            var input = ReadInput();
            if (input is null)
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            if (input.StartsWith('/'))
            {
                if (!HandleCommand(input.Trim()))
                {
                    break;
                }
                continue;
            }

            await SendAsync(input).ConfigureAwait(false);
        }

        AnsiConsole.MarkupLine("[grey]Goodbye![/]");
    }

    private void RenderHeader()
    {
        if (!Console.IsOutputRedirected)
        {
            AnsiConsole.Clear();
        }
        var info = new Grid().AddColumn().AddColumn();
        info.AddRow(
            new Markup($"[bold {AgentColor}]AG-UI Chat[/]"),
            new Markup("[grey]basic chat over the AG-UI protocol[/]")
        );
        info.AddRow(new Markup("[grey]endpoint[/]"), new Text(endpoint));
        info.AddRow(
            new Markup("[grey]commands[/]"),
            new Markup("[grey]/help  /new  /clear  /exit[/]")
        );

        AnsiConsole.Write(
            new Panel(info).RoundedBorder().BorderColor(Color.MediumPurple1).Padding(1, 0)
        );
        AnsiConsole.WriteLine();
    }

    private static string? ReadInput()
    {
        AnsiConsole.Markup($"[bold {UserColor}]❯[/] ");
        return Console.ReadLine();
    }

    /// <returns>false when the app should exit.</returns>
    private bool HandleCommand(string command)
    {
        switch (command.ToLowerInvariant())
        {
            case "/exit" or "/quit":
                return false;
            case "/new":
                _history.Clear();
                RenderHeader();
                AnsiConsole.MarkupLine("[grey]Started a new conversation.[/]\n");
                break;
            case "/clear":
                RenderHeader();
                break;
            case "/help":
                var table = new Table()
                    .Border(TableBorder.None)
                    .HideHeaders()
                    .AddColumn("c")
                    .AddColumn("d");
                table.AddRow($"[{UserColor}]/new[/]", "[grey]start a new conversation[/]");
                table.AddRow(
                    $"[{UserColor}]/clear[/]",
                    "[grey]clear the screen (keeps history)[/]"
                );
                table.AddRow($"[{UserColor}]/exit[/]", "[grey]quit[/]");
                table.AddRow("[grey]Ctrl+C[/]", "[grey]cancel the response being generated[/]");
                AnsiConsole.Write(table);
                AnsiConsole.WriteLine();
                break;
            default:
                AnsiConsole.MarkupLine(
                    $"[yellow]Unknown command:[/] {Markup.Escape(command)} [grey](try /help)[/]\n"
                );
                break;
        }

        return true;
    }

    private async Task SendAsync(string text)
    {
        _history.Add(new ChatMessage(ChatRole.User, text));

        using var cts = new CancellationTokenSource();
        void OnCancel(object? _, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            cts.Cancel();
        }

        Console.CancelKeyPress += OnCancel;
        var reply = new StringBuilder();
        try
        {
            await StreamReplyAsync(reply, cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            AnsiConsole.MarkupLine("\n[yellow]⏹ Cancelled[/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"\n[red]✖ Request failed:[/] {Markup.Escape(ex.Message)}");
            if (ex.InnerException is { } inner)
            {
                AnsiConsole.MarkupLine($"[grey]{Markup.Escape(inner.Message)}[/]");
            }
        }
        finally
        {
            Console.CancelKeyPress -= OnCancel;
        }

        if (reply.Length > 0)
        {
            _history.Add(new ChatMessage(ChatRole.Assistant, reply.ToString()));
        }

        AnsiConsole.WriteLine();
    }

    private async Task StreamReplyAsync(StringBuilder reply, CancellationToken ct)
    {
        await using var updates = chatClient
            .GetStreamingResponseAsync(_history, options: null, ct)
            .GetAsyncEnumerator(ct);

        // Spinner until the first update arrives.
        var hasFirst = false;
        await AnsiConsole
            .Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse(AgentColor))
            .StartAsync(
                "[grey]Thinking… (Ctrl+C to cancel)[/]",
                async _ => hasFirst = await updates.MoveNextAsync().ConfigureAwait(false)
            )
            .ConfigureAwait(false);

        var textStarted = false;
        while (hasFirst)
        {
            var update = updates.Current;
            foreach (var content in update.Contents)
            {
                switch (content)
                {
                    case FunctionCallContent call:
                        EndTextBlock(ref textStarted);
                        AnsiConsole.MarkupLine(
                            $"[{ToolColor}]● {Markup.Escape(call.Name)}({Markup.Escape(FormatArguments(call.Arguments))})[/]"
                        );
                        break;
                    case FunctionResultContent result:
                        EndTextBlock(ref textStarted);
                        AnsiConsole.MarkupLine(
                            $"[{ToolColor}]  ⎿ {Markup.Escape(Truncate(result.Result?.ToString() ?? string.Empty, 200))}[/]"
                        );
                        break;
                    case TextContent { Text.Length: > 0 } t:
                        if (!textStarted)
                        {
                            AnsiConsole.Markup($"[bold {AgentColor}]●[/] ");
                            textStarted = true;
                        }
                        reply.Append(t.Text);
                        AnsiConsole.Write(new Text(t.Text));
                        break;
                    case ErrorContent error:
                        EndTextBlock(ref textStarted);
                        AnsiConsole.MarkupLine($"[red]✖ {Markup.Escape(error.Message)}[/]");
                        break;
                }
            }

            hasFirst = await updates.MoveNextAsync().ConfigureAwait(false);
        }

        EndTextBlock(ref textStarted);
    }

    private static void EndTextBlock(ref bool textStarted)
    {
        if (textStarted)
        {
            AnsiConsole.WriteLine();
            textStarted = false;
        }
    }

    private static string FormatArguments(IDictionary<string, object?>? args) =>
        args is null ? string.Empty : string.Join(", ", args.Select(a => $"{a.Key}: {a.Value}"));

    private static string Truncate(string value, int max)
    {
        var single = value.ReplaceLineEndings(" ");
        return single.Length <= max ? single : single[..max] + "…";
    }
}
