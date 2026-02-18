 using System.Net.Http.Json;
using System.Text.Json;
using static System.Net.WebRequestMethods;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly TokenService _tokenService;

    public AuthService(HttpClient http, TokenService tokenService)
    {
        _http = http;
        _tokenService = tokenService;
    }



public async Task<bool> LoginAsync(string usuario, string password)
{
    var response = await _http.PostAsJsonAsync(
        "api/auth/login",
        new
        {
            Usuario = usuario,
            Password = password
        });

    var raw = await response.Content.ReadAsStringAsync();

    Console.WriteLine($"STATUS: {response.StatusCode}");
    Console.WriteLine($"BODY: {raw}");

    if (!response.IsSuccessStatusCode)
        return false;

    var result = JsonSerializer.Deserialize<LoginResponse>(
        raw,
        new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

    if (result == null || string.IsNullOrEmpty(result.token))
        return false;

    await _tokenService.SaveTokenAsync(result.token, result.rol);

    return true;
}


}

