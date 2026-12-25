using RMS.Application.DTOs.Jobs;
using RMS.Domain.Entities;


namespace RMS.Application.Interfaces
{
    public interface IJobRepository
    {
       
            Task<IEnumerable<Job>> GetAllAsync();

            Task<Job?> GetByIdAsync(Guid id);

            Task<Job> AddAsync(Job job);

            Task UpdateAsync(Job job);
        
    }
}
