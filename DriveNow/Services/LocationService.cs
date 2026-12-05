using System.Net;
using System.Net.Http.Json;
using DriveNow.Models;

namespace DriveNow.Services;

public class LocationService
{
    private readonly HttpClient _httpClient;
    
    public LocationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (httpClient.BaseAddress == null)
        {
            _httpClient.BaseAddress = new Uri("https://egolance.com/api/locations/");
        }
    }
    
    public string? LastError { get; set; }

    public async Task<List<Location>> GetAllAsync()
    {
        LastError = null;
        try
        {
            var locations = await _httpClient.GetFromJsonAsync<List<Location>>("");
            return locations ?? [];
        }
        catch (HttpRequestException)
        {
            LastError = "Unable to load rental locations from the server.";
            return [];
        }
        catch (Exception)
        {
            LastError = "Unexpected error occured while loading rental locations.";
            return [];
        }
    }

    public async Task<Location?> GetByIdAsync(int id)
    {
        LastError = null;
        try
        {
            return await _httpClient.GetFromJsonAsync<Location>($"{id}");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            LastError = $"Location #{id} was not found.";
            return null;
        }
        catch (HttpRequestException)
        {
            LastError = "Unable to load location details.";
            return null;
        }
        catch (Exception)
        {
            LastError = "Unexpected error occured while loading location details.";
            return null;
        }
    }
}