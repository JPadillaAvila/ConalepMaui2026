using System.Net.Http.Json;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly TokenService _tokenService;

    public ApiService(TokenService tokenService)
    {
        _tokenService = tokenService;

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7050/")
        };
    }

    //private async Task AgregarJwtAsync()
    //{
    //    var token = await _tokenService.ObtenerTokenAsync();

    //    if (!string.IsNullOrWhiteSpace(token))
    //    {
    //        _httpClient.DefaultRequestHeaders.Authorization =
    //            new System.Net.Http.Headers.AuthenticationHeaderValue(
    //                "Bearer", token);
    //    }
    //}

    //public async Task<bool> RegistrarUsuarioAsync(
    //    string usuario,
    //    string password,
    //    string rol)
    //{
    //    await AgregarJwtAsync();

    //    var response = await _httpClient.PostAsJsonAsync(
    //        "api/auth/register",
    //        new { Usuario = usuario, Password = password, Rol = rol });

    //    return response.IsSuccessStatusCode;
    //}
}
