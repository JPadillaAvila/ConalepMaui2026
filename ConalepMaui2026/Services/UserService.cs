using ConalepMaui2026.Dtos;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class UserService
{
    private readonly HttpClient _http;
    private readonly TokenService _tokenService;

    public UserService(HttpClient http, TokenService tokenService)
    {
        _http = http;
        _tokenService = tokenService;
    }

    public async Task<bool> RegisterAsync(string email, string password, string role)
    {
        var token = await _tokenService.GetTokenAsync();

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _http.PostAsJsonAsync("auth/register", new
        {
            email,
            password,
            role
        });

        return response.IsSuccessStatusCode;
    }
    public async Task<bool> CrearUsuarioAsync(
        string usuario,
        string password,
        string rol)
    {
        var token = await _tokenService.GetTokenAsync();

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _http.PostAsJsonAsync(
            "api/auth/register",
            new
            {
                Usuario = usuario,
                Password = password,
                Rol = rol
            });

        return response.IsSuccessStatusCode;
    }
    public async Task<List<UserDto>> GetUsersAsync()
    {
        var token = await _tokenService.GetTokenAsync();

        if (string.IsNullOrEmpty(token))
            throw new UnauthorizedAccessException("No hay token");

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _http.GetAsync("api/users");

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            throw new UnauthorizedAccessException("No eres administrador");

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<UserDto>>();
    }
    public async Task DeleteUserAsync(int id)
    {
        var token = await _tokenService.GetTokenAsync();

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _http.DeleteAsync($"api/users/{id}");

        response.EnsureSuccessStatusCode();
    }

}
