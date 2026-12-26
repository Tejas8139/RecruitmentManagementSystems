using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IInterviewRepository
    {
        Task<Interview> AddAsync(Interview interview);

        Task UpdateAsync(Interview interview);

        Task<Interview?> GetByIdAsync(Guid interviewId);

        Task<IEnumerable<Interview>> GetByJobApplicationIdAsync(Guid jobApplicationId);


        Task<bool> HasActiveInterviewAsync(Guid jobApplicationId);
    }
}
