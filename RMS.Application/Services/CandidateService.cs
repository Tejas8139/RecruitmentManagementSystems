using RMS.Application.DTOs.Candidate;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _candidateRepository;
        public CandidateService(ICandidateRepository candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }
        public async Task<CandidateResponce> CreateCandidateAsync(CreateCandidateRequest request)
        {
            var candidate = new Candidate
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                ExperienceYears = request.ExperienceYears
            };

            await _candidateRepository.AddAsync(candidate);

            return new CandidateResponce
            {
                Id = candidate.Id,
                FirstName = candidate.FirstName,
                LastName = candidate.LastName,
                Email = candidate.Email,
                PhoneNumber = candidate.PhoneNumber,
                ExperienceYears = candidate.ExperienceYears,
            };
        }

        public async Task<IEnumerable<CandidateResponce>> GetAllCandidatesAsync()
        {
            var candidates = await _candidateRepository.ListAllAsync();

            if (candidates == null || !candidates.Any())
            {
                throw new Exception("No candidates found.");
            }

            var candidateResponses = candidates.Select(c => new CandidateResponce
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email
            });
            return candidateResponses;
        }

        public async Task<CandidateResponce> GetCandidateByIdAsync(Guid candidateId)
        {
            var Candidate = await _candidateRepository.GetByIdAsync(candidateId);

            if(Candidate == null)
            {
                throw new Exception($"Candidate with ID {candidateId} not found.");
            }

            return new CandidateResponce
            {
                Id = Candidate.Id,
                FirstName = Candidate.FirstName,
                LastName = Candidate.LastName,
                Email = Candidate.Email
            };
        }

        public async Task<CandidateResponce> UpdateCandidateAsync(Guid candidateId, UpdateCandidateRequest request)
        {
            var candidate = await _candidateRepository.GetByIdAsync(candidateId);

            if (candidate == null)
            {
                throw new Exception($"Candidate with ID {candidateId} not found.");
            }

            // Update candidate properties
            candidate.FirstName = request.FirstName;
            candidate.LastName = request.LastName;
            candidate.Email = request.Email;

            await _candidateRepository.UpdateAsync(candidate);

            return new CandidateResponce
            {
                Id = candidate.Id,
                FirstName = candidate.FirstName,
                LastName = candidate.LastName,
                Email = candidate.Email
            };
        }
    }
}

