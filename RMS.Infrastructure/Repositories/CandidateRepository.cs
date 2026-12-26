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

        public async Task<bool> ExistsByEmailAsync(string email, Guid? excludeCandidateId = null)
        {
            return await _context.Candidates.AnyAsync(c =>c.Email == email &&
                (!excludeCandidateId.HasValue ||c.Id != excludeCandidateId.Value));
        }

        public async Task<Candidate?> GetByIdAsync(Guid candidateId)
        {
            return await _context.Candidates.FindAsync(candidateId);
        }

        public async Task<Candidate?> GetByUserIdAsync(Guid? userId)
        {
            return await _context.Candidates.AsNoTracking().FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<IEnumerable<Candidate>> ListAllAsync()
        {
            return await _context.Candidates.AsNoTracking().ToListAsync();
        }

        public Task UpdateAsync(Candidate? candidate)
        {
            return _context.SaveChangesAsync();

        }
    }
}
