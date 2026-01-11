using System;
using System.Text.Json.Serialization;

namespace SlnGestionRH.Models;

/// <summary>
/// Réponse du webhook n8n après analyse du quiz.
/// </summary>
public class WebhookResponse
{
    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTime? Timestamp { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("aiRecommendations")]
    public string AiRecommendations { get; set; } = string.Empty;

    [JsonPropertyName("summary")]
    public string Summary { get; set; } = string.Empty;
}

