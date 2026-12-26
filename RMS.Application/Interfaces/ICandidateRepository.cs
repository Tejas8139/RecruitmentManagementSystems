using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface ICandidateRepository
    {
        Task <IEnumerable<Candidate>> ListAllAsync();

        Task<Candidate?> GetByIdAsync(Guid candidateId);

        Task<Candidate> AddAsync(Candidate candidate);

        Task UpdateAsync(Candidate? candidate);

        Task<bool> ExistsByEmailAsync(string email, Guid? excludeCandidateId = null);

        Task<Candidate?> GetByUserIdAsync(Guid? userId);
    }
}
