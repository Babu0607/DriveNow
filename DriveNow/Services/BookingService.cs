using System.Net;
using System.Net.Http.Json;
using DriveNow.Models;

namespace DriveNow.Services;

public class BookingService
{
    
    private readonly HttpClient _httpClient;
    public BookingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (_httpClient.BaseAddress == null)
        {
            _httpClient.BaseAddress = new Uri("https://egolance.com/api/bookings/");
        }
    }
    
    public string? LastError { get; set; }

    public async Task<List<Booking>> GetAllAsync()
    {
        LastError = null;
        try
        {
            var bookings = await _httpClient.GetFromJsonAsync<List<Booking>>("");
            return bookings ?? [];
        }
        catch (HttpRequestException)
        {
            LastError = "No load bookings from the server.";
            return [];
        }
        catch (Exception)
        {
            LastError = "An error occured while retrieving the bookings.";
            return [];
        }
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        LastError = null;
        try
        {
            return await _httpClient.GetFromJsonAsync<Booking>($"{id}");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            LastError = $"Booking #{id} was not found.";
            return null;
        }
        catch (HttpRequestException)
        {
            LastError = "Unable to load booking details.";
            return null;
        }
        catch (Exception)
        {
            LastError = "Unexpected error occured while loading the booking.";
            return null;
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> CreateAsync(Booking booking)
    {
        LastError = null;
        try
        {
            var response = await _httpClient.PostAsJsonAsync("", booking);
            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }
            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                LastError = "Booking Conflict: that vehicle already has an overlapping booking or " +
                            "is unavailable for the selected dates.";
                return (false, LastError);
            }

            var details = await response.Content.ReadAsStringAsync();
            LastError = string.IsNullOrWhiteSpace(details)
                ? "Couldn't create booking. Please select the date car."
                : details;
            return (false, LastError);
        }
        catch (Exception)
        {
            LastError = "Unexpected error occurred while creating booking.";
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

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                LastError = $"Booking #{id} was not found.";
                return (false, LastError);
            }

            LastError = "Couldn't delete booking.";
            return (false, LastError);
        }
        catch (HttpRequestException)
        {
            LastError = "Unable to connect to the bookings service.";
            return (false, LastError);
        }
        catch (Exception)
        {
            LastError = "Unexpected error occurred while deleting the booking.";
            return (false, LastError);
        }
    }
}