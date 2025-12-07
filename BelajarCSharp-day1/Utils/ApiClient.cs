using System.Net.Http.Json;

namespace BelajarCSharp.Utils;

public class ApiClient
{
    private readonly HttpClient _client = new();

    public async Task GetPublicApiData()
    {
        Console.WriteLine("Mengambil data API...");

        var response = await _client.GetStringAsync("https://");

        Console.WriteLine(response[..300] + "...");
    }
}
