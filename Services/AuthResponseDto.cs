using System.Text.Json.Serialization;

public class AuthResponseDto
{
    [JsonPropertyName("token")]
    public string? Token { get; set; }
}
