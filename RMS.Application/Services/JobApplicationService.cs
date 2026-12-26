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
        private readonly ICandidateRepository _candidateRepository;
        private readonly IJobRepository _jobRepository;

        public JobApplicationService(
     IJobApplicationRepository jobApplicationRepository,
     ICandidateRepository candidateRepository,
     IJobRepository jobRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _candidateRepository = candidateRepository;
            _jobRepository = jobRepository;
        }

        public async Task<ApplicationResponse> CreateJobApplicationAsync(Guid? userId, ApplyJobRequest request)
        {
            // TODO: Validate candidate, job, and application rules.
            // Validate IDs
            if (/*request.CandidateId == Guid.Empty ||*/ request.JobId == Guid.Empty)
                throw new ArgumentException("Invalid Candidate or Job ID.");

            // Check candidate
            var candidate = await _candidateRepository.GetByIdAsync(request.CandidateId);

            if (candidate == null)
                throw new ArgumentException("Candidate not found.");

            // Check job
            var job = await _jobRepository.GetByIdAsync(request.JobId);

            if (job == null)
                throw new ArgumentException("Job not found.");

            if (job.Status != JobStatus.Open)
                throw new InvalidOperationException("Job is not open.");

            // Check existing applications
            if (await _jobApplicationRepository.HasSelectedApplicationAsync(request.CandidateId))
                throw new InvalidOperationException("Candidate has already been selected.");

            if (await _jobApplicationRepository.HasActiveApplicationAsync(request.CandidateId))
                throw new InvalidOperationException("Candidate already has an active application.");

            if (await _jobApplicationRepository.HasAppliedToJobAsync(
                request.CandidateId, request.JobId))
                throw new InvalidOperationException("Candidate has already applied to this job.");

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

        public async Task<IEnumerable<ApplicationResponse>> GetByCandidateIdAsync(Guid candidateId)
        {
            var applications = await _jobApplicationRepository.GetByCandidateIdAsync(candidateId);

            return applications.Select(x => new ApplicationResponse
            {
                Id = x.Id,
                CandidateId = x.CandidateId,
                JobId = x.JobId,
                Status = x.Status,
                AppliedAt = x.AppliedAt
            }).ToList();
        }

        public async Task<IEnumerable<ApplicationResponse>> GetByJobIdAsync(Guid jobId)
        {
            var applications = await _jobApplicationRepository.GetByJobIdAsync(jobId);

            return applications.Select(x => new ApplicationResponse
            {
                Id = x.Id,
                CandidateId = x.CandidateId,
                JobId = x.JobId,
                Status = x.Status,
                AppliedAt = x.AppliedAt
            }).ToList();
        }
        public async Task<ApplicationResponse?> GetJobApplicationByIdAsync(Guid applicationId)
        {
            var jobApplication = await _jobApplicationRepository.GetByIdAsync(applicationId);
            if (jobApplication == null)
            {
                return null;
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



        public async Task<ApplicationResponse?> UpdateJobApplicationStatusAsync(Guid applicationId, UpdateApplicationStatusRequest request)
        {

            var jobApplication = await _jobApplicationRepository.GetByIdAsync(applicationId);
            if (jobApplication == null)
            {
                return null;
            }

            if (!request.Status.HasValue || !Enum.IsDefined(request.Status.Value))
            {
                throw new ArgumentException("Invalid application status.");
            }

            if (jobApplication.Status == ApplicationStatus.Rejected ||
                jobApplication.Status == ApplicationStatus.Selected)
            {
                throw new InvalidOperationException(
                    "Cannot update a completed application.");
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
