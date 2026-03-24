using Blazored.LocalStorage;
using DoliTime.Client.Models;

namespace DoliTime.Client.Services;

public class ConfigService
{
    private const string ConfigKey = "dolibarr_config";
    private readonly ILocalStorageService _localStorage;
    private DolibarrConfig? _cached;

    public ConfigService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task<DolibarrConfig> GetConfigAsync()
    {
        _cached ??= await _localStorage.GetItemAsync<DolibarrConfig>(ConfigKey) ?? new DolibarrConfig();
        return _cached;
    }

    public async Task SaveConfigAsync(DolibarrConfig config)
    {
        _cached = config;
        await _localStorage.SetItemAsync(ConfigKey, config);
    }

    public async Task<bool> IsConfiguredAsync()
    {
        var config = await GetConfigAsync();
        return !string.IsNullOrWhiteSpace(config.BaseUrl) && !string.IsNullOrWhiteSpace(config.ApiKey);
    }

    public void ClearCache() => _cached = null;
}
