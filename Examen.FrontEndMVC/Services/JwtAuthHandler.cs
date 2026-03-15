using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Examen.FrontEndMVC.Services;

public class JwtAuthHandler : DelegatingHandler
{
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private static string? _cachedToken;
    private static DateTime _tokenExpiration = DateTime.MinValue;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public JwtAuthHandler(IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await GetTokenAsync(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken);
    }

    private async Task<string> GetTokenAsync(CancellationToken cancellationToken)
    {
        if (_cachedToken != null && DateTime.UtcNow < _tokenExpiration.AddMinutes(-2))
            return _cachedToken;

        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            if (_cachedToken != null && DateTime.UtcNow < _tokenExpiration.AddMinutes(-2))
                return _cachedToken;

            var baseUrl = _configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5212";
            if (!baseUrl.EndsWith('/')) baseUrl += "/";
            var username = _configuration["ApiCredentials:Username"] ?? "admin";
            var password = _configuration["ApiCredentials:Password"] ?? "Examen2026!";

            var client = _httpClientFactory.CreateClient("AuthClient");
            client.BaseAddress = new Uri(baseUrl);

            var loginPayload = new { Username = username, Password = password };
            var content = new StringContent(
                JsonSerializer.Serialize(loginPayload), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/auth/login", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var loginResponse = JsonSerializer.Deserialize<LoginTokenResponse>(json, JsonOptions);

            _cachedToken = loginResponse!.Token;
            _tokenExpiration = loginResponse.Expiration;

            return _cachedToken;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private class LoginTokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }
}
