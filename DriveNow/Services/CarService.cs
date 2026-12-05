using System.Net;
using System.Net.Http.Json;
using DriveNow.Models;

namespace DriveNow.Services;

public class CarService
{
    private readonly HttpClient _httpClient;

    public CarService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (_httpClient.BaseAddress == null)
        {
            httpClient.BaseAddress = new Uri("https://egolance.com/api/cars/");
        }
    }

    public string? LastError { get; private set; }

    public async Task<List<Car>> GetCarsAsync()
    {
        LastError = null;
        try
        {
            var cars = await _httpClient.GetFromJsonAsync<List<Car>>("");
            return cars ?? [];
        }
        catch (HttpRequestException)
        {
            LastError = "Unable to get cars.";
            return [];
        }
        catch (Exception)
        {
            LastError = "Unexpected error.";
            return [];
        }
    }

    public async Task<Car?> GetByIdAsync(int id)
    {
        LastError = null;
        try
        {
            return await _httpClient.GetFromJsonAsync<Car>($"{id}");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            LastError = $"Car #{id} was not found.";
            return null;
        }
        catch (HttpRequestException)
        {
            LastError = "Unable to load car details. Please try again.";
            return null;
        }
        catch (Exception)
        {
            LastError = "Unexpected error.";
            return null;
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> CreateAsync(Car car)
    {
        LastError = null;
        try
        {
            var response = await _httpClient.PostAsJsonAsync("", car);
            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                LastError = "Car already exists.";
                return (false, LastError);
            }

            var details = await response.Content.ReadAsStringAsync();
            LastError = string.IsNullOrWhiteSpace(details) ? "Couldn't create new car." : details;
            return (false, LastError);
        }
        catch (HttpRequestException)
        {
            LastError = "Unable to connect to the cars service.";
            return (false, LastError);
        }
        catch (Exception)
        {
            LastError = "Unexpected error while adding new car.";
            return (false, LastError);
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(int id, Car car)
    {
        LastError = null;
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"{id}", car);
            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                LastError = "Another car already uses this registration number.";
                return (false, LastError);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                LastError = $"Car #{id} was not found.";
                return (false, LastError);
            }

            var details = await response.Content.ReadAsStringAsync();
            LastError = string.IsNullOrWhiteSpace(details)
                ? "Could not update car. Please check your input values."
                : details;
            return (false, LastError);
        }
        catch (HttpRequestException)
        {
            LastError = "Unable to connect to the cars service.";
            return (false, LastError);
        }
        catch (Exception)
        {
            LastError = "Unexpected error while updating car.";
            return (false, LastError);
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(int id)
    {
        LastError = null;
        try
        {
            var response = await _httpClient.DeleteAsync($"{id}");
            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                LastError = "This car has active bookings and can't be deleted.";
                return (false, LastError);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                LastError = $"Car #{id} was not found.";
                return (false, LastError);
            }

            LastError = "Couldn't delete car. Please try again.";
            return (false, LastError);
        }
        catch (HttpRequestException)
        {
            LastError = "Unable to connect to the cars service.";
            return (false, LastError);
        }
        catch (Exception)
        {
            LastError = "Unexpected error while deleting car.";
            return (false, LastError);
        }
    }
}