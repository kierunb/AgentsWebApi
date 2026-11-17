using AGUI.Client;
using AGUIClientConsoleApp;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var endpoint = args.Length > 0 ? args[0] : "https://localhost:7147/agui/assistant";

using var httpClient = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
var aguiClient = new AGUIChatClient(new(httpClient, endpoint));

await new ChatApp(aguiClient, endpoint).RunAsync().ConfigureAwait(false);
