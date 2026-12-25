using RMS.Application.DTOs.Applications;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        public JobApplicationService(IJobApplicationRepository jobApplicationRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
        }
        public async Task<ApplicationResponse> CreateJobApplicationAsync(ApplyJobRequest request)
        {
            // TODO: Validate candidate, job, and application rules.

            var jobApplication = await _jobApplicationRepository.AddAsync(
                new JobApplication
                {
                    Id = Guid.NewGuid(),
                    CandidateId = request.CandidateId,
                    JobId = request.JobId,
                    Status = ApplicationStatus.Applied,
                    AppliedAt = DateTimeOffset.UtcNow
                });

            return new ApplicationResponse
            {
                Id = jobApplication.Id,
                CandidateId = jobApplication.CandidateId,
                JobId = jobApplication.JobId,
                Status = jobApplication.Status,
                AppliedAt = DateTimeOffset.UtcNow
            };
        }

        public async Task<IEnumerable<ApplicationResponse>> GetAllJobApplicationsAsync()
        {
            var jobApplications = await _jobApplicationRepository.GetAllAsync();
            return jobApplications.Select(ja => new ApplicationResponse
            {
                Id = ja.Id,
                CandidateId = ja.CandidateId,
                JobId = ja.JobId,
                Status = ja.Status,
                AppliedAt = ja.AppliedAt
            });
        }

        public async Task<ApplicationResponse> GetJobApplicationByIdAsync(Guid applicationId)
        {
            var jobApplication = await _jobApplicationRepository.GetByIdAsync(applicationId);
            if (jobApplication == null)
            {
                throw new InvalidOperationException("Job application not found");
            }

            return new ApplicationResponse
            {
                Id = jobApplication.Id,
                CandidateId = jobApplication.CandidateId,
                JobId = jobApplication.JobId,
                Status = jobApplication.Status,
                AppliedAt = jobApplication.AppliedAt
            };
        }

        public async Task<ApplicationResponse> UpdateJobApplicationStatusAsync(UpdateApplicationStatusRequest request)
        {
            var jobApplication = await _jobApplicationRepository.GetByIdAsync(request.ApplicationId);
            if (jobApplication == null)
            {
                throw new InvalidOperationException("Job application not found");
            }

            jobApplication.Status = request.Status;
            await _jobApplicationRepository.UpdateAsync(jobApplication);

            return new ApplicationResponse
            {
                Id = jobApplication.Id,
                CandidateId = jobApplication.CandidateId,
                JobId = jobApplication.JobId,
                Status = jobApplication.Status,
                AppliedAt = jobApplication.AppliedAt
            };
        }
    }
}
