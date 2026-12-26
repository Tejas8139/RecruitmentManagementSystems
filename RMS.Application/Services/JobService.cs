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
            var jobs = await _jobRepository.GetAllAsync();

            return jobs.Select(job => new JobResponse
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                DepartmentId = job.DepartmentId,
                Location = job.Location,
                MinimumExperience = job.MinimumExperience,
                MaximumExperience = job.MaximumExperience,
                Status = job.Status,
                CreatedAt = job.CreatedAt
            }).ToList();
        }

        public async Task<JobResponse?> GetJobByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Job ID cannot be empty.", nameof(id));
            }
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null)
            {
                return null;
            }

            var jobResponse = new JobResponse
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                DepartmentId = job.DepartmentId,
            };
            return jobResponse;
        }

        public async Task<bool> CloseJobAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid Job ID.");

            var job = await _jobRepository.GetByIdAsync(id);

            if (job == null)
                return false;
                                                                                                
            job.Status = JobStatus.Closed;

            await _jobRepository.UpdateAsync(job);

            return true;
        }
        public async Task<JobResponse?> UpdateJobAsync(Guid id, UpdateJobRequest request)
        {
           var existingJob = await _jobRepository.GetByIdAsync(id);
            if (existingJob == null)
            {
                throw new Exception($"Job with ID {id} not found.");
            }
            if(existingJob.Title!=string.Empty && existingJob.Description != string.Empty && existingJob.DepartmentId != Guid.Empty && existingJob.Location != string.Empty)
            {
                throw new Exception($"Job with ID {id} already has all required fields filled.");
            }

            existingJob.Title = request.Title;
            existingJob.Description = request.Description;
            existingJob.DepartmentId = request.DepartmentId;
            existingJob.MaximumExperience = request.MaximumExperience;
            existingJob.MinimumExperience = request.MinimumExperience;
            existingJob.Location = request.Location;

            await _jobRepository.UpdateAsync(existingJob);

            var jobResponse = new JobResponse
            {
                Id = existingJob.Id,
                Title = existingJob.Title,
                Description = existingJob.Description,
                DepartmentId = existingJob.DepartmentId,
                MaximumExperience = existingJob.MaximumExperience,
                MinimumExperience = existingJob.MinimumExperience,
                Location = existingJob.Location,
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
               Location = job.Location,
               MinimumExperience = job.MinimumExperience,
               MaximumExperience = job.MaximumExperience,
               Status = JobStatus.Open,
               CreatedAt = DateTime.UtcNow
           });
            var jobResponse = new JobResponse
            {
                Id = Guid.NewGuid(),
                Title = newJob.Title,
                Description = newJob.Description,
                DepartmentId = newJob.DepartmentId,
                Location = newJob.Location,
                MinimumExperience = newJob.MinimumExperience,
                MaximumExperience = newJob.MaximumExperience,
                Status = newJob.Status,
                CreatedAt = DateTime.UtcNow
            };
            return jobResponse;
        }
    }
}
