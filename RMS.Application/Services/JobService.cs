using RMS.Application.DTOs.Jobs;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Services
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;

        public JobService(IJobRepository jobRepository)
        {
            _jobRepository = jobRepository;
        }

        public async Task<IEnumerable<JobResponse>> GetAllJobsAsync()
        {
            //Get all jobs from the repository
            var jobs = await _jobRepository.GetAllAsync();
            //Convert Convert entities into DTOs
            var JobResponses = jobs.Select(job => new JobResponse
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                DepartmentId = job.DepartmentId,
                Status = job.Status,
                MinimumExperience = job.MinimumExperience,
                MaximumExperience = job.MaximumExperience,
                Location = job.Location
            });

            return JobResponses;
        }

        public async Task<JobResponse> GetJobByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Job ID cannot be empty.", nameof(id));
            }
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null)
            {
                throw new Exception("Job not found.");
            }

            var jobResponse = new JobResponse
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                DepartmentId = job.DepartmentId,
                Status = job.Status
            };
            return jobResponse;
        }

        public async Task<bool> CloseJobAsync(Guid id)
        {
            var JobId = await _jobRepository.GetByIdAsync(id);
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Job ID cannot be empty.", nameof(id));
            }
            JobId.Status = JobStatus.Closed;
            await _jobRepository.UpdateAsync(JobId);
            return true;
        }
        public async Task<JobResponse> UpdateJobAsync(Guid id, UpdateJobRequest request)
        {
           var existingJob = await _jobRepository.GetByIdAsync(id);
            if (existingJob == null)
            {
                throw new Exception($"Job with ID {id} not found.");
            }

            existingJob.Title = request.Title;
            existingJob.Description = request.Description;
            existingJob.DepartmentId = request.DepartmentId;
            existingJob.Status = request.Status;

            await _jobRepository.UpdateAsync(existingJob);

            var jobResponse = new JobResponse
            {
                Id = existingJob.Id,
                Title = existingJob.Title,
                Description = existingJob.Description,
                DepartmentId = existingJob.DepartmentId,
                Status = existingJob.Status
            };
            return jobResponse;
        }

        public async Task<JobResponse> CreateJobAsync(CreateJobRequest job)
        {
           var newJob = await _jobRepository.AddAsync(new Job
           {
               Title = job.Title,
               Description = job.Description,
               DepartmentId = job.DepartmentId,
               Status = job.Status
           });
            var jobResponse = new JobResponse
            {
                Id = newJob.Id,
                Title = newJob.Title,
                Description = newJob.Description,
                DepartmentId = newJob.DepartmentId,
                Status = newJob.Status
            };
            return jobResponse;
        }
    }
}
