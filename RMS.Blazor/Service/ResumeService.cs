using System.Net.Http.Headers;

namespace RMS.Blazor.Services;

public class ResumeService
{
    private readonly HttpClient _httpClient;

    public ResumeService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> UploadResumeAsync(
        Guid applicationId,
        Stream fileStream,
        string fileName)
    {
        using var content = new MultipartFormDataContent();

        content.Add(
            new StringContent(applicationId.ToString()),
            "jobApplicationId");

        using var fileContent = new StreamContent(fileStream);

        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue("application/pdf");

        content.Add(fileContent, "file", fileName);

        var response = await _httpClient.PostAsync(
            "api/resumes/upload",
            content);

        return response.IsSuccessStatusCode;
    }
}