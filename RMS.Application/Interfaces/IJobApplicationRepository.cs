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

        Task<JobApplication> AddAsync(JobApplication job);

        Task UpdateAsync(JobApplication job);
    }
}
