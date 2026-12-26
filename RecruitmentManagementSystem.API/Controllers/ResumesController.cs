using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.Interfaces;

namespace RecruitmentManagementSystem.API.Controllers
{
    public class ResumesController : CustomControllerBase
    {
        private readonly IResumeService _resumeService;

        public ResumesController(IResumeService resumeService)
        {
            _resumeService = resumeService;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(5 * 1024 * 1024 + 65536)]
        public async Task<IActionResult> UploadResume(
            [FromForm] Guid jobApplicationId,
            [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please select a file.");

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest("Maximum file size is 5 MB.");

            if (!string.Equals(
                Path.GetExtension(file.FileName),
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only PDF files are allowed.");
            }

            await using var stream = file.OpenReadStream();

            var response = await _resumeService.UploadResumeAsync(
                jobApplicationId,
                file.FileName,
                stream);

            return CreatedAtAction(
                nameof(DownloadResume),
                new { id = response.Id },
                response);
        }

        [HttpGet("{id:guid}/download")]
        public async Task<IActionResult> DownloadResume(Guid id)
        {
            var result = await _resumeService.DownloadResumeAsync(id);

            if (result == null)
                return NotFound("Resume not found.");

            return File(
                result.Value.Content,
                "application/pdf",
                result.Value.FileName);
        }
    }
}
