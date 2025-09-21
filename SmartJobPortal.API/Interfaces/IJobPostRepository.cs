using SmartJobPortal.API.Models;

namespace SmartJobPortal.API.Interfaces
{
    public interface IJobPostRepository
    {
        Task<IEnumerable<JobPost>> GetAllAsync();
        Task<JobPost> GetByIdAsync(int id);
        Task<JobPost> CreateAsync(JobPost jobPost);
        Task UpdateAsync(JobPost jobPost);
        Task DeleteAsync(int id);
    }
}
