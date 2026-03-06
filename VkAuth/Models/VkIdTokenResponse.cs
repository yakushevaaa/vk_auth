using System.Text.Json.Serialization;

namespace VkAuth.Models
{
    /// <summary>
    /// Ответ VK ID при обмене кода авторизации или refresh_token на токены.
    /// </summary>
    public class VkIdTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; } = string.Empty;

        [JsonPropertyName("id_token")]
        public string IdToken { get; set; } = string.Empty;

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; } = string.Empty;

        [JsonPropertyName("user_id")]
        public long? UserId { get; set; }

        // В случае ошибки VK ID может вернуть error / error_description
        [JsonPropertyName("error")]
        public string? Error { get; set; }

        [JsonPropertyName("error_description")]
        public string? ErrorDescription { get; set; }
    }
}