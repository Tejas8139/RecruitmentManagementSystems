using Microsoft.AspNetCore.Mvc;
using RMS.Application.DTOs.Applications;
using RMS.Application.Interfaces;
using RMS.Application.Services;

namespace RecruitmentManagementSystem.API.Controllers
{
    public class ApplicationsController : CustomControllerBase
    {
        private readonly IJobApplicationService _jobApplicationService;

        public ApplicationsController(IJobApplicationService jobApplicationService)
        {
            _jobApplicationService = jobApplicationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllApplications()
        {
            var applications = await _jobApplicationService.GetAllJobApplicationsAsync();
            return Ok(applications);
        }

        [HttpGet("{applicationId}")]
        public async Task<IActionResult> GetApplicationById(Guid applicationId)
        {
            var application = await _jobApplicationService.GetJobApplicationByIdAsync(applicationId);
            return Ok(application);
        }

        [HttpPost]
        public async Task<IActionResult> CreateApplication([FromBody] ApplicationResponse request)
        {
            var application = await _jobApplicationService.CreateJobApplicationAsync(new ApplyJobRequest
            {
                CandidateId = request.CandidateId,
                JobId = request.JobId
            });
            return CreatedAtAction(nameof(GetApplicationById), new { applicationId = application.Id }, application);
        }

        [HttpPatch("{applicationId}/status")]
        public async Task<IActionResult> UpdateApplicationStatus(UpdateApplicationStatusRequest request)
        {
            var application = await _jobApplicationService.UpdateJobApplicationStatusAsync(request);

            return Ok(application);
        }
    }
}
