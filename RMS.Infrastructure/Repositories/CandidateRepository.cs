using Microsoft.EntityFrameworkCore;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using RMS.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Infrastructure.Repositories
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly ApplicationDbContext _context;
        public CandidateRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Candidate> AddAsync(Candidate candidate)
        {
            await _context.Candidates.AddAsync(candidate);
            await _context.SaveChangesAsync();
            return candidate;
        }

        public async Task<Candidate> GetByIdAsync(Guid candidateId)
        {
            var candidate = await _context.Candidates.FindAsync(candidateId);
            if (candidate == null)
            {
                throw new Exception($"Candidate with ID {candidateId} not found.");
            }
            return candidate;
        }

        public async Task<IEnumerable<Candidate>> ListAllAsync()
        {
            return await _context.Candidates.AsNoTracking().ToListAsync();
        }

        public Task UpdateAsync(Candidate candidate)
        {
            var existingCandidate = _context.Candidates.Find(candidate.Id);
            if (existingCandidate == null)
            {
                throw new Exception($"Candidate with ID {candidate.Id} not found.");
            }
            existingCandidate.FirstName = candidate.FirstName;
            existingCandidate.LastName = candidate.LastName;
            existingCandidate.Email = candidate.Email;
            _context.Candidates.Update(existingCandidate);
            return _context.SaveChangesAsync();

        }
    }
}
