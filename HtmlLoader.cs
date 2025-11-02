using System.Net.Http;
using System.Threading.Tasks;

public class HtmlLoader
{
    public static async Task<string> Load(string url)
    {
        using var client = new HttpClient();
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }
}
