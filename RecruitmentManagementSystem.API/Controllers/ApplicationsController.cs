using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.DTOs.Applications;
using RMS.Application.Interfaces;
using RMS.Application.Services;
using System.Security.Claims;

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

        //[HttpPost]
        //public async Task<IActionResult> CreateApplication([FromBody] ApplicationResponse request)
        //{
        //    var application = await _jobApplicationService.CreateJobApplicationAsync(new ApplyJobRequest
        //    {
        //        //CandidateId = request.CandidateId,
        //        JobId = request.JobId

        //    });
        //    return CreatedAtAction(nameof(GetApplicationById), new { applicationId = application.Id },application);
        //}

        [HttpPatch("{applicationId}/status")]
       public async Task<IActionResult> UpdateApplicationStatus(Guid applicationId, [FromBody] UpdateApplicationStatusRequest request)
        {
            var application = await _jobApplicationService.UpdateJobApplicationStatusAsync(applicationId, request);
            return Ok(application);
        }
        [HttpGet("candidate/{candidateId}")]
        public async Task<IActionResult> GetApplicationsByCandidateId(Guid candidateId)
        {
            var applications = await _jobApplicationService.GetByCandidateIdAsync(candidateId);
            return Ok(applications);
        }
        [HttpGet("job/{jobId}")]
        public async Task<IActionResult> GetApplicationsByJobId(Guid jobId)
        {
            var applications = await _jobApplicationService.GetByJobIdAsync(jobId);
            return Ok(applications);
        }

        [Authorize(Roles = "Candidate")]
        [HttpPost]
        [Authorize(Roles = "Candidate")]
        [HttpPost]
        public async Task<ActionResult<ApplicationResponse>> ApplyForJob([FromBody] ApplyJobRequest request)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var application = await _jobApplicationService
                .CreateJobApplicationAsync(userId, request);

            return CreatedAtAction(
                nameof(GetApplicationById),
                new { applicationId = application.Id },
                application);
        }
    }
}
