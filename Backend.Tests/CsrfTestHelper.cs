using System.Net.Http.Json;
using System.Text.Json;

public static class CsrfTestHelper
{
    private static async Task<string> GetTokenAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/csrf-token");
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<JsonElement>();
        return data.GetProperty("token").GetString()!;
    }

    public static async Task<HttpResponseMessage> PostAsJsonWithCsrfAsync<T>(
        HttpClient client,
        string url,
        T data)
    {
        var token = await GetTokenAsync(client);

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(data)
        };

        request.Headers.Add("X-CSRF-TOKEN", token);

        return await client.SendAsync(request);
    }

    public static async Task<HttpResponseMessage> PutAsJsonWithCsrfAsync<T>(
        HttpClient client,
        string url,
        T data)
    {
        var token = await GetTokenAsync(client);

        using var request = new HttpRequestMessage(HttpMethod.Put, url)
        {
            Content = JsonContent.Create(data)
        };

        request.Headers.Add("X-CSRF-TOKEN", token);

        return await client.SendAsync(request);
    }

    public static async Task<HttpResponseMessage> DeleteWithCsrfAsync(
        HttpClient client,
        string url)
    {
        var token = await GetTokenAsync(client);

        using var request = new HttpRequestMessage(HttpMethod.Delete, url);

        request.Headers.Add("X-CSRF-TOKEN", token);

        return await client.SendAsync(request);
    }
}