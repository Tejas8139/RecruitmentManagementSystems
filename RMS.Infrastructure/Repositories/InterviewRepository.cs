using Microsoft.EntityFrameworkCore;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using RMS.Infrastructure.Data;

namespace RMS.Infrastructure.Repositories
{
    public class InterviewRepository : IInterviewRepository
    {
        private readonly ApplicationDbContext _context;
        public InterviewRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Interview> AddAsync(Interview interview)
        {
            var result = await _context.Interviews.AddAsync(interview);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<bool> CancleAsync(Guid interviewId)
        {
            var interview = await _context.Interviews.FindAsync(interviewId);
            if (interview == null)
                return false;

            interview.Status = Domain.Enum.InterviewStatus.Cancelled; // Assuming you have a Status property
            _context.Interviews.Update(interview);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> CompleteAsync(Guid interviewId)
        {
            var interview = await _context.Interviews.FindAsync(interviewId);
            if (interview == null)
                return false;
            interview.Status = Domain.Enum.InterviewStatus.Completed; // Assuming you have a Status property
            _context.Interviews.Update(interview);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Interview> GetByIdAsync(Guid interviewId)
        {
            return await _context.Interviews.FindAsync(interviewId);
        }
        

        public async Task<IEnumerable<Interview>> GetByJobApplicationIdAsync(Guid jobApplicationId)
        {
            var interviews = await _context.Interviews
                .Where(i => i.JobApplicationId == jobApplicationId).AsNoTracking()
                .ToListAsync();
            return interviews;
        }

        public async Task<Interview> UpdateAsync(Interview interview)
        {
            _context.Interviews.Update(interview);
            await _context.SaveChangesAsync();
            return interview;
        }
    }
}
