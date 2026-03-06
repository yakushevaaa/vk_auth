using System.Text.Json;
using System.Text.Json.Serialization;

namespace VkAuth.Models
{
    /// <summary>
    /// Маскированная информация о пользователе VK ID,
    /// полученная через метод public_info по id_token.
    /// </summary>
    public class VkIdUserInfo
    {
        [JsonPropertyName("sub")]
        public string Sub { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("family_name")]
        public string? FamilyName { get; set; }

        [JsonPropertyName("picture")]
        public string? Picture { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("phone_number")]
        public string? PhoneNumber { get; set; }

        [JsonPropertyName("gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("birthdate")]
        public string? Birthdate { get; set; }

        // Для диагностики/совместимости: если VK вернёт поля в другом формате или обёртке
        [JsonExtensionData]
        public Dictionary<string, JsonElement>? Extra { get; set; }
    }
}