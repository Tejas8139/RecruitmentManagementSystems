using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.DTOs.Jobs;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using System.Collections;

namespace RecruitmentManagementSystem.API.Controllers
{
    public class JobsController : CustomControllerBase
    {
        private readonly IJobService _jobService;

        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]
        public async Task<ActionResult <IEnumerable<JobResponse>>> GetAllJobs()
        {
            var jobs = await _jobService.GetAllJobsAsync();
            if(jobs == null || !jobs.Any())
            {
                return NotFound("No jobs found.");
            }
            return Ok(jobs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<JobResponse>> GetJobById(Guid id)
        {
            var job = await _jobService.GetJobByIdAsync(id);
            if (job == null)
            {
                return NotFound($"Job with ID {id} not found.");
            }
            return Ok(job);
        }

        [HttpPost]
        public async Task<ActionResult<JobResponse>> CreateJob(CreateJobRequest request)
        {
            var job = await _jobService.CreateJobAsync(request);
            return CreatedAtAction(nameof(GetJobById), new { id = job.Id }, job);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<JobResponse>> UpdateJob(Guid id, UpdateJobRequest request)
        {
            var job = await _jobService.UpdateJobAsync(id, request);
            if (job == null)
            {
                return NotFound($"Job with ID {id} not found.");
            }
            return Ok(job);
        }

        [HttpPost("{id}/close")]
        public async Task<ActionResult<bool>> CloseJob(Guid id)
        {
            var result = await _jobService.CloseJobAsync(id);
            if (!result)
            {
                return NotFound($"Job with ID {id} not found.");
            }
            return Ok(result);
        }

    }
}
