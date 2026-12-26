using RMS.Application.DTOs.Applications;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IJobApplicationService
    {
        Task<IEnumerable<ApplicationResponse>> GetAllJobApplicationsAsync();

        Task<ApplicationResponse?> GetJobApplicationByIdAsync(Guid applicationId);

        Task<ApplicationResponse?> UpdateJobApplicationStatusAsync(Guid applicationId, UpdateApplicationStatusRequest request);

        Task<ApplicationResponse> CreateJobApplicationAsync(Guid? userId, ApplyJobRequest request);

        Task<IEnumerable<ApplicationResponse>> GetByCandidateIdAsync(Guid candidateId);

        Task<IEnumerable<ApplicationResponse>> GetByJobIdAsync(Guid jobId);

        Task<IEnumerable<ApplicationResponse>> GetMyApplicationsAsync(Guid userId);
    }
}
