using Microsoft.Maui.Storage;

public class TokenService
{
    private const string TokenKey = "auth_token";
    private const string RoleKey = "auth_role";

    public async Task SaveTokenAsync(string token, string role)
    {
        await SecureStorage.SetAsync(TokenKey, token);
        await SecureStorage.SetAsync(RoleKey, role);
    }

    public async Task<string?> GetTokenAsync()
    {
        return await SecureStorage.GetAsync(TokenKey);
    }

    public async Task<string?> GetRoleAsync()
    {
        return await SecureStorage.GetAsync(RoleKey);
    }

    public async Task RemoveTokenAsync()
    {
        SecureStorage.Remove(TokenKey);
        SecureStorage.Remove(RoleKey);
        await Task.CompletedTask;
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrWhiteSpace(token);
    }
}
