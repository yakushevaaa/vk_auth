namespace VkAuth.Models
{
    /// <summary>
    /// Запрос с фронтенда для обмена кода авторизации VK ID на токены.
    /// </summary>
    public class VkCallbackRequest
    {
        public string Code { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public string CodeVerifier { get; set; } = string.Empty;
    }
}