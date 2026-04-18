using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<JokeTools>();

await builder.Build().RunAsync();

[McpServerToolType]
public class JokeTools
{
    private static readonly string[] Jokes =
    {
        "Why don't scientists trust atoms? Because they make up everything.",
        "I told my wife she was drawing her eyebrows too high. She looked surprised.",
        "Why did the scarecrow win an award? Because he was outstanding in his field.",
        "I'm reading a book about anti-gravity. It's impossible to put down.",
        "Why don't skeletons fight each other? They don't have the guts.",
        "What do you call fake spaghetti? An impasta.",
        "I would tell you a construction joke, but I'm still working on it.",
        "Why did the bicycle fall over? Because it was two tired.",
        "I'm on a seafood diet. I see food and I eat it.",
        "Parallel lines have so much in common. It's a shame they'll never meet.",
        "What do you call cheese that isn't yours? Nacho cheese.",
        "I used to play piano by ear, but now I use my hands.",
        "Why did the math book look sad? Because it had too many problems.",
        "Did you hear about the claustrophobic astronaut? He just needed a little space.",
        "I'm terrified of elevators, so I'm going to start taking steps to avoid them.",
        "Why don't eggs tell jokes? They'd crack each other up.",
        "What's orange and sounds like a parrot? A carrot.",
        "I only know 25 letters of the alphabet. I don't know y.",
        "Why did the coffee file a police report? It got mugged.",
        "I tried to catch fog yesterday. Mist.",
        "Why was the computer cold? It left its Windows open.",
        "Time flies like an arrow. Fruit flies like a banana.",
        "What do you call a fish with no eyes? Fsh.",
        "I'm writing a book on reverse psychology. Please don't buy it.",
        "Why did the programmer quit his job? Because he didn't get arrays.",
    };

    private static readonly Random Rng = new();

    [McpServerTool, Description("Tells a fun joke.")]
    public static string GetJoke()
    {
        lock (Rng)
        {
            return Jokes[Rng.Next(Jokes.Length)];
        }
    }
}
