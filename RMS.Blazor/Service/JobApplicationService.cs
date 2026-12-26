using RMS.Blazor.Models;
using System.Net.Http.Json;

namespace RMS.Blazor.Services;

public class JobApplicationService
{
    private readonly HttpClient _httpClient;

    public JobApplicationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> ApplyForJobAsync(Guid jobId)
    {
        var request = new
        {
            JobId = jobId
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/applications",
            request);

        return response.IsSuccessStatusCode;
    }

    public async Task<List<ApplicationResponse>> GetMyApplicationsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ApplicationResponse>>("api/applications/my") ?? new();
    }
}