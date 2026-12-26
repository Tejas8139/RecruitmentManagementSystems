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
        public async Task<CandidateResponse> CreateCandidateAsync(CreateCandidateRequest request)
        {
            var candidate = new Candidate
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                ExperienceYears = request.ExperienceYears,
                CurrentLocation = request.CurrentLocation
            };

            await _candidateRepository.AddAsync(candidate);

            return new CandidateResponse
            {
                Id = candidate.Id,
                FirstName = candidate.FirstName,
                LastName = candidate.LastName,
                Email = candidate.Email,
                PhoneNumber = candidate.PhoneNumber,
                ExperienceYears = candidate.ExperienceYears,
                CurrentLocation = candidate.CurrentLocation
            };
        }

        public async Task<IEnumerable<CandidateResponse>> GetAllCandidatesAsync()
        {
            var candidates = await _candidateRepository.ListAllAsync();
            var candidateResponses = candidates.Select(c => new CandidateResponse
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                PhoneNumber = c.PhoneNumber,
                ExperienceYears = c.ExperienceYears,
                CurrentLocation = c.CurrentLocation
            });
            return candidateResponses;
        }

        public async Task<CandidateResponse?> GetCandidateByIdAsync(Guid candidateId)
        {
            var Candidate = await _candidateRepository.GetByIdAsync(candidateId);

            if(Candidate == null)
            {
                throw new Exception($"Candidate with ID {candidateId} not found.");
            }

            return new CandidateResponse
            {
                Id = Candidate.Id,
                FirstName = Candidate.FirstName,
                LastName = Candidate.LastName,
                Email = Candidate.Email
            };
        }

        public async Task<CandidateResponse?> UpdateCandidateAsync(Guid candidateId, UpdateCandidateRequest request)
        {
            var candidate = await _candidateRepository.GetByIdAsync(candidateId);

            if (candidate == null)
            {
                throw new Exception($"Candidate with ID {candidateId} not found.");
            }
            var email = request.Email.Trim();

            if (await _candidateRepository.ExistsByEmailAsync(email))
            {
                throw new InvalidOperationException("Candidate email already exists.");
            }

            // Update candidate properties
            candidate.FirstName = request.FirstName;
            candidate.LastName = request.LastName;
            candidate.Email = request.Email;
            candidate.PhoneNumber = request.PhoneNumber;
            candidate.ExperienceYears = request.ExperienceYears;
            candidate.CurrentLocation = request.CurrentLocation;

            await _candidateRepository.UpdateAsync(candidate);

            return new CandidateResponse
            {
                Id = candidate.Id,
                FirstName = candidate.FirstName,
                LastName = candidate.LastName,
                Email = candidate.Email
            };
        }
    }
}

