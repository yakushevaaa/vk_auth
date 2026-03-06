namespace VkAuth.Models
{
    /// <summary>
    /// Объединённый ответ API: токены VK ID и данные пользователя.
    /// </summary>
    public class VkAuthResultDto
    {
        public VkIdTokenResponse Tokens { get; set; } = new();
        public VkIdUserInfo? UserInfo { get; set; }
    }
}
