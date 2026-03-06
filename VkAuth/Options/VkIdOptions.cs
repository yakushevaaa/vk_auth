namespace VkAuth.Options;

public class VkIdOptions
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string RedirectUri { get; set; } = string.Empty;
    public string ApiVersion { get; set; } = "5.131";

    // Для обмена кода на токены в PKCE-флоу используется /oauth2/auth
    public string TokenEndpoint => "https://id.vk.ru/oauth2/auth";
    // Для получения маскированных данных по id_token
    public string UserInfoEndpoint => "https://id.vk.ru/oauth2/public_info";
}

