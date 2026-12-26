using Microsoft.EntityFrameworkCore;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using RMS.Domain.Enum;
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


        public async Task<bool> HasActiveApplicationAsync(Guid candidateId)
        {
            return await _context.JobApplications.AnyAsync(j =>
                j.CandidateId == candidateId &&
                j.Status != ApplicationStatus.Rejected &&
                j.Status != ApplicationStatus.Selected);
        }

        public async Task<bool> HasAppliedToJobAsync(Guid candidateId, Guid jobId)
        {
            var hasApplied = await _context.JobApplications.AnyAsync(j => j.CandidateId == candidateId && j.JobId == jobId);
            return hasApplied;
        }

        public async Task<bool> HasSelectedApplicationAsync(Guid candidateId)
        {
            var hasSelectedApplication = await _context.JobApplications.AnyAsync(j => j.CandidateId == candidateId && j.Status == Domain.Enum.ApplicationStatus.Selected);      
            return hasSelectedApplication;
        }

        public async Task<IEnumerable<JobApplication>> GetByCandidateIdAsync(Guid candidateId)
        {
            return await _context.JobApplications
                .AsNoTracking()
                .Where(x => x.CandidateId == candidateId)
                .ToListAsync();
        }

        public async Task<IEnumerable<JobApplication>> GetByJobIdAsync(Guid jobId)
        {
            return await _context.JobApplications
                .AsNoTracking()
                .Where(x => x.JobId == jobId)
                .ToListAsync();
        }
    }
}
