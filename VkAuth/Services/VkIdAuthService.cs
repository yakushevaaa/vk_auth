using System.Text.Json;
using Microsoft.Extensions.Options;
using VkAuth.Models;
using VkAuth.Options;

namespace VkAuth.Services;

/// <summary>
/// Реализация сервиса интеграции с VK ID.
/// Выполняет HTTP-запросы к id.vk.ru для обмена кодов на токены, обновления токенов и получения public_info.
/// </summary>
public class VkIdAuthService : IVkIdAuthService
{
    private readonly HttpClient _httpClient;
    private readonly VkIdOptions _options;
    private readonly ILogger<VkIdAuthService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public VkIdAuthService(
        HttpClient httpClient,
        IOptions<VkIdOptions> options,
        ILogger<VkIdAuthService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<VkIdTokenResponse> ExchangeCodeForTokensAsync(
        string code,
        string codeVerifier,
        string deviceId,
        CancellationToken ct = default)
    {
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("grant_type", "authorization_code"),
            new KeyValuePair<string, string>("code", code),
            new KeyValuePair<string, string>("code_verifier", codeVerifier),
            new KeyValuePair<string, string>("client_id", _options.ClientId),
            // redirect_uri ОБЯЗАТЕЛЬНО должен совпадать с тем, что использовался на шаге authorize
            new KeyValuePair<string, string>("redirect_uri", _options.RedirectUri),
            new KeyValuePair<string, string>("device_id", deviceId)
        });

        using var response = await _httpClient.PostAsync(_options.TokenEndpoint, content, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("VK ID token exchange failed: {Status} {Body}", response.StatusCode, body);
            throw new HttpRequestException($"VK ID token exchange failed with status {(int)response.StatusCode}");
        }

        var tokenResponse = JsonSerializer.Deserialize<VkIdTokenResponse>(body, JsonOptions)
                           ?? new VkIdTokenResponse();

        if (!string.IsNullOrEmpty(tokenResponse.Error))
        {
            _logger.LogWarning("VK ID token exchange error: {Error} {Description}", tokenResponse.Error, tokenResponse.ErrorDescription);
            throw new HttpRequestException($"VK ID token exchange error: {tokenResponse.Error}");
        }

        return tokenResponse;
    }

    /// <inheritdoc />
    public async Task<VkIdTokenResponse> RefreshTokensAsync(
        string refreshToken,
        string deviceId,
        CancellationToken ct = default)
    {
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("grant_type", "refresh_token"),
            new KeyValuePair<string, string>("refresh_token", refreshToken),
            new KeyValuePair<string, string>("client_id", _options.ClientId),
            new KeyValuePair<string, string>("device_id", deviceId),
        });

        using var response = await _httpClient.PostAsync(_options.TokenEndpoint, content, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("VK ID token refresh failed: {Status} {Body}", response.StatusCode, body);
            throw new HttpRequestException($"VK ID token refresh failed with status {(int)response.StatusCode}");
        }

        var tokenResponse = JsonSerializer.Deserialize<VkIdTokenResponse>(body, JsonOptions)
                           ?? new VkIdTokenResponse();

        if (!string.IsNullOrEmpty(tokenResponse.Error))
        {
            _logger.LogWarning("VK ID token refresh error: {Error} {Description}", tokenResponse.Error, tokenResponse.ErrorDescription);
            throw new HttpRequestException($"VK ID token refresh error: {tokenResponse.Error}");
        }

        return tokenResponse;
    }

    /// <inheritdoc />
    public async Task<VkIdUserInfo> GetUserInfoAsync(
        string idToken,
        CancellationToken ct = default)
    {
        // Согласно доке: POST /oauth2/public_info с form-urlencoded телом
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("client_id", _options.ClientId),
            new KeyValuePair<string, string>("id_token", idToken)
        });

        using var response = await _httpClient.PostAsync(_options.UserInfoEndpoint, content, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("VK ID public_info failed: {Status} {Body}", response.StatusCode, body);
            throw new HttpRequestException($"VK ID public_info failed with status {(int)response.StatusCode}");
        }

        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.TryGetProperty("error", out var errEl) && errEl.ValueKind == JsonValueKind.String)
            {
                var err = errEl.GetString();
                var desc = root.TryGetProperty("error_description", out var descEl) && descEl.ValueKind == JsonValueKind.String
                    ? descEl.GetString()
                    : null;

                _logger.LogWarning("VK ID public_info error: {Error} {Description}", err, desc);
                throw new HttpRequestException($"VK ID public_info error: {err}");
            }

            if (!root.TryGetProperty("user", out var userEl) || userEl.ValueKind != JsonValueKind.Object)
            {
                _logger.LogWarning("VK ID public_info unexpected payload: {Body}", body);
                return new VkIdUserInfo();
            }

            var userInfo = new VkIdUserInfo();

            if (userEl.TryGetProperty("user_id", out var uidEl) && uidEl.ValueKind != JsonValueKind.Null)
            {
                userInfo.Sub = uidEl.ToString();
            }
            if (userEl.TryGetProperty("first_name", out var fnEl) && fnEl.ValueKind == JsonValueKind.String)
            {
                userInfo.Name = fnEl.GetString();
            }
            if (userEl.TryGetProperty("last_name", out var lnEl) && lnEl.ValueKind == JsonValueKind.String)
            {
                userInfo.FamilyName = lnEl.GetString();
            }
            if (userEl.TryGetProperty("avatar", out var avEl) && avEl.ValueKind == JsonValueKind.String)
            {
                userInfo.Picture = avEl.GetString();
            }
            if (userEl.TryGetProperty("email", out var emEl) && emEl.ValueKind == JsonValueKind.String)
            {
                userInfo.Email = emEl.GetString();
            }
            if (userEl.TryGetProperty("phone", out var phEl) && phEl.ValueKind == JsonValueKind.String)
            {
                userInfo.PhoneNumber = phEl.GetString();
            }

            return userInfo;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse VK ID public_info response: {Body}", body);
            throw;
        }
    }
}

