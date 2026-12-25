using RMS.Application.DTOs.Jobs;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IJobService
    {
        Task<JobResponse> CreateJobAsync(CreateJobRequest request);

        Task<IEnumerable<JobResponse>> GetAllJobsAsync();

        Task<JobResponse?> GetJobByIdAsync(Guid id);

        Task<JobResponse?> UpdateJobAsync(Guid id, UpdateJobRequest request);

        Task<bool> CloseJobAsync(Guid id);
    }
}
