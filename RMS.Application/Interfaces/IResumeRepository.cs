using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IResumeRepository
    {
        Task<Resume> AddAsync(Resume resume);

        Task<Resume?> GetByIdAsync(Guid id);

        Task<bool> ExistsByJobApplicationIdAsync(Guid jobApplicationId);
    }
}
