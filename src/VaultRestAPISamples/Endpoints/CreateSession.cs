using System.Net.Http.Json;
using System.Text.Json;

namespace VaultRestAPISamples.Endpoints;

// POST {VAULT_BASE_URL}/AutodeskDM/Services/api/vault/v2/sessions
//
// Environment variables required:
//   VAULT_BASE_URL    e.g. http://10.50.81.120
//   VAULT_USER_NAME
//   VAULT_PASSWORD
//   VAULT_SERVER      Vault server host (often same machine running Vault)
//   VAULT_VAULT       Vault name to sign into
public static class CreateSession
{
    private const string Path = "/AutodeskDM/Services/api/vault/v2/sessions";

    public static async Task<int> RunAsync()
    {
        var baseUrl = RequireEnv("VAULT_BASE_URL");
        var body = new
        {
            userName = RequireEnv("VAULT_USER_NAME"),
            password = RequireEnv("VAULT_PASSWORD"),
            server   = RequireEnv("VAULT_SERVER"),
            vault    = RequireEnv("VAULT_VAULT"),
        };

        using var http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        using var response = await http.PostAsJsonAsync(Path, body);

        var payload = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}");
        Console.WriteLine(Pretty(payload));
        return response.IsSuccessStatusCode ? 0 : 2;
    }

    private static string RequireEnv(string name)
        => Environment.GetEnvironmentVariable(name)
           ?? throw new InvalidOperationException($"Missing environment variable: {name}");

    private static string Pretty(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
        }
        catch
        {
            return json;
        }
    }
}
