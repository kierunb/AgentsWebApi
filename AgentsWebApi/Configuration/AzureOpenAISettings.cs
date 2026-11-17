using System.ComponentModel.DataAnnotations;

namespace AgentsWebApi.Configuration;

public class AzureOpenAISettings
{
    public const string ConfigurationSection = "AzureOpenAI";

    [MinLength(5)]
    [Required]
    public required string Endpoint { get; init; }

    [MinLength(5)]
    [Required]
    public required string ApiKey { get; init; }

    [MinLength(5)]
    [Required]
    public required string Model { get; init; }
}
