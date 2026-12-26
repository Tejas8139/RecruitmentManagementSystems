using Microsoft.EntityFrameworkCore;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using RMS.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Infrastructure.Repositories
{
    public class ResumeRepository : IResumeRepository
    {
        private readonly ApplicationDbContext _context;

        public ResumeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Resume> AddAsync(Resume resume)
        {
            _context.Resumes.Add(resume);

            await _context.SaveChangesAsync();

            return resume;
        }

        public async Task<Resume?> GetByIdAsync(Guid id)
        {
            return await _context.Resumes.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> ExistsByJobApplicationIdAsync(
            Guid jobApplicationId)
        {
            return await _context.Resumes.AnyAsync(r => r.JobApplicationId == jobApplicationId);
        }
    }
}
