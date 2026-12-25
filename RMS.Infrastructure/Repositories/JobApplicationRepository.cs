using Microsoft.EntityFrameworkCore;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using RMS.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Infrastructure.Repositories
{
    public class JobApplicationRepository : IJobApplicationRepository
    {
        private readonly ApplicationDbContext _context;

        public JobApplicationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<JobApplication> AddAsync(JobApplication job)
        {
            await _context.JobApplications.AddAsync(job);
            await _context.SaveChangesAsync();
            return job;
        }

        public async Task<IEnumerable<JobApplication>> GetAllAsync()
        {
            return await _context.JobApplications.AsNoTracking().ToListAsync();
        }

        public async Task<JobApplication?> GetByIdAsync(Guid id)
        {
            return await _context.JobApplications.AsNoTracking().FirstOrDefaultAsync(j => j.Id == id);
        }
        
        public async Task UpdateAsync(JobApplication job)
        {
            _context.JobApplications.Update(job);
            await _context.SaveChangesAsync();
        }
    }
}
