using RMS.Application.DTOs.Candidate;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface ICandidateService
    {
        Task<IEnumerable<CandidateResponce>> GetAllCandidatesAsync();

        Task<CandidateResponce> GetCandidateByIdAsync(Guid candidateId);

        Task<CandidateResponce> CreateCandidateAsync(CreateCandidateRequest request);

        Task<CandidateResponce> UpdateCandidateAsync(Guid candidateId, UpdateCandidateRequest request);
    }
}
