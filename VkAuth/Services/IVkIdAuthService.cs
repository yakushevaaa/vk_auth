using VkAuth.Models;

namespace VkAuth.Services;

/// <summary>
/// Сервис интеграции с VK ID:
/// обмен кода авторизации на токены, обновление токенов и получение данных пользователя.
/// </summary>
public interface IVkIdAuthService
{
    /// <summary>
    /// Обменивает код авторизации VK ID на набор токенов (access, refresh, id).
    /// </summary>
    /// <param name="code">Код авторизации, полученный после VKID.Auth.login().</param>
    /// <param name="codeVerifier">PKCE code_verifier, сгенерированный на фронтенде для данного запроса.</param>
    /// <param name="deviceId">Идентификатор устройства/сессии, переданный VK ID SDK.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Ответ VK ID с токенами и дополнительными полями.</returns>
    Task<VkIdTokenResponse> ExchangeCodeForTokensAsync(string code, string codeVerifier, string deviceId, CancellationToken ct = default);

    /// <summary>
    /// Обновляет набор токенов VK ID по refresh_token.
    /// </summary>
    /// <param name="refreshToken">Refresh token, полученный на предыдущем шаге.</param>
    /// <param name="deviceId">Идентификатор устройства/сессии, использованный при первичной авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Обновлённый набор токенов VK ID.</returns>
    Task<VkIdTokenResponse> RefreshTokensAsync(string refreshToken, string deviceId, CancellationToken ct = default);

    /// <summary>
    /// Получает маскированные данные пользователя VK ID по id_token через метод public_info.
    /// </summary>
    /// <param name="idToken">ID token пользователя (JWT), выданный VK ID.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Минимальный набор данных пользователя (имя, маскированные телефон и почта, аватар).</returns>
    Task<VkIdUserInfo> GetUserInfoAsync(string idToken, CancellationToken ct = default);
}
