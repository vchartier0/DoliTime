using System.Net.Http.Headers;
using System.Net.Http.Json;
using DoliTime.Client.Models;

namespace DoliTime.Client.Services;

public class DolibarrApiService
{
    private readonly HttpClient _http;
    private readonly ConfigService _config;

    public DolibarrApiService(HttpClient http, ConfigService config)
    {
        _http = http;
        _config = config;
    }

    private async Task<HttpRequestMessage> CreateRequest(HttpMethod method, string endpoint, HttpContent? content = null)
    {
        var config = await _config.GetConfigAsync();
        var request = new HttpRequestMessage(method, $"{config.BaseUrl}/api/index.php{endpoint}");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Add("DOLAPIKEY", config.ApiKey);
        if (content != null)
            request.Content = content;
        return request;
    }

    public async Task<DolibarrUser> GetCurrentUserAsync()
    {
        var request = await CreateRequest(HttpMethod.Get, "/users/info");
        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DolibarrUser>()
            ?? throw new Exception("Failed to deserialize user");
    }

    public async Task<List<DolibarrProject>> GetProjectsAsync()
    {
        var request = await CreateRequest(HttpMethod.Get, "/projects?sortfield=t.ref&sortorder=ASC&limit=100&status=1");
        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<DolibarrProject>>() ?? [];
    }

    public async Task<List<DolibarrTask>> GetTasksAsync(string projectId)
    {
        var request = await CreateRequest(HttpMethod.Get, $"/tasks?sortfield=t.ref&sortorder=ASC&limit=100&sqlfilters=(t.fk_projet:=:{projectId})");
        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<DolibarrTask>>() ?? [];
    }

    public async Task<List<DolibarrTimeSpent>> GetTimeSpentAsync(string taskId)
    {
        var request = await CreateRequest(HttpMethod.Get, $"/tasks/{taskId}/timespent");
        var response = await _http.SendAsync(request);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return [];
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<DolibarrTimeSpent>>() ?? [];
    }

    public async Task AddTimeSpentAsync(DolibarrTimeSpent timeSpent)
    {
        var request = await CreateRequest(
            HttpMethod.Post,
            $"/tasks/{timeSpent.TaskId}/timespent",
            JsonContent.Create(timeSpent));
        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            await GetCurrentUserAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
