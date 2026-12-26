using RMS.Application.DTOs.Candidate;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface ICandidateService
    {
        Task<IEnumerable<CandidateResponse>> GetAllCandidatesAsync();

        Task<CandidateResponse?> GetCandidateByIdAsync(Guid candidateId);

        Task<CandidateResponse> CreateCandidateAsync(CreateCandidateRequest request);

        Task<CandidateResponse?> UpdateCandidateAsync(Guid candidateId, UpdateCandidateRequest request);
    }
}
