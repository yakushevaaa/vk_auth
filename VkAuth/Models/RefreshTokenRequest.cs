namespace VkAuth.Models
{
    /// <summary>
    /// Запрос на обновление токенов VK ID по refresh_token.
    /// </summary>
    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
    }
}