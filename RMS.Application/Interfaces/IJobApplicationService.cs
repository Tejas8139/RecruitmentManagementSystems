using RMS.Application.DTOs.Applications;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IJobApplicationService
    {
        Task<IEnumerable<ApplicationResponse>> GetAllJobApplicationsAsync();

        Task<ApplicationResponse> GetJobApplicationByIdAsync(Guid applicationId);

        Task<ApplicationResponse> UpdateJobApplicationStatusAsync(UpdateApplicationStatusRequest request);

        Task<ApplicationResponse> CreateJobApplicationAsync(ApplyJobRequest request);
    }
}
