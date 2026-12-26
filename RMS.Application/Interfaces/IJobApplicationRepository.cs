using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IJobApplicationRepository
    {
        Task<IEnumerable<JobApplication>> GetAllAsync();

        Task<JobApplication?> GetByIdAsync(Guid id);

        Task<JobApplication> AddAsync(JobApplication application);

        Task UpdateAsync(JobApplication? job);

        Task<bool> HasActiveApplicationAsync(Guid candidateId);

        Task<bool> HasAppliedToJobAsync(Guid candidateId, Guid jobId);

        Task<bool> HasSelectedApplicationAsync(Guid candidateId);
        Task<IEnumerable<JobApplication>> GetByCandidateIdAsync(Guid candidateId);
        Task<IEnumerable<JobApplication>> GetByJobIdAsync(Guid jobId);
    }
}
