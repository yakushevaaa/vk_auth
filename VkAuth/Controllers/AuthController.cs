using Microsoft.AspNetCore.Mvc;
using VkAuth.Models;
using VkAuth.Services;

namespace VkAuth.Controllers;

/// <summary>
/// Контроллер авторизации через VK ID.
/// Реализует обмен кода авторизации на токены и обновление токенов VK ID.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IVkIdAuthService _vkAuthService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IVkIdAuthService vkAuthService, ILogger<AuthController> logger)
    {
        _vkAuthService = vkAuthService;
        _logger = logger;
    }

    /// <summary>
    /// Обрабатывает результат авторизации VK ID:
    /// принимает code, code_verifier и device_id с фронтенда, обменивает их на токены и запрашивает public_info.
    /// </summary>
    /// <param name="request">Данные, полученные от VK ID SDK (code, deviceId, codeVerifier).</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Набор токенов VK ID и маскированная информация о пользователе.</returns>
    [HttpPost("vk/callback")]
    public async Task<ActionResult<VkAuthResultDto>> VkCallback([FromBody] VkCallbackRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Code) ||
            string.IsNullOrWhiteSpace(request.CodeVerifier) ||
            string.IsNullOrWhiteSpace(request.DeviceId))
        {
            return BadRequest(new { error = "code, codeVerifier and deviceId are required" });
        }

        try
        {
            var tokens = await _vkAuthService.ExchangeCodeForTokensAsync(
                request.Code,
                request.CodeVerifier,
                request.DeviceId,
                ct);
            var userInfo = await _vkAuthService.GetUserInfoAsync(tokens.IdToken, ct);

            var result = new VkAuthResultDto
            {
                Tokens = tokens,
                UserInfo = userInfo
            };

            return Ok(result);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "VK ID API error during callback");
            return StatusCode(502, new { error = "VK ID service unavailable" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during VK auth callback");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Обновляет access_token VK ID по refresh_token.
    /// </summary>
    /// <param name="request">Запрос с refreshToken и deviceId.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Обновлённый набор токенов VK ID.</returns>
    [HttpPost("vk/refresh")]
    public async Task<ActionResult<VkIdTokenResponse>> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken) || string.IsNullOrWhiteSpace(request.DeviceId))
        {
            return BadRequest(new { error = "refreshToken and deviceId are required" });
        }

        try
        {
            var tokens = await _vkAuthService.RefreshTokensAsync(request.RefreshToken, request.DeviceId, ct);

            // При необходимости здесь же можно снова дернуть user_info
            // var userInfo = await _vkAuthService.GetUserInfoAsync(tokens.AccessToken, ct);

            return Ok(tokens);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "VK ID API error during refresh");
            return StatusCode(502, new { error = "VK ID service unavailable" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during VK token refresh");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}

