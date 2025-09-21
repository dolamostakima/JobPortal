using Microsoft.EntityFrameworkCore;
using SmartJobPortal.API.Data;
using SmartJobPortal.API.Interfaces;
using SmartJobPortal.API.Models;

namespace SmartJobPortal.API.Repositories
{
    public class JobPostRepository : IJobPostRepository
    {
        private readonly ApplicationDbContext _context;

        public JobPostRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<JobPost>> GetAllAsync()
        {
            return await _context.JobPosts.ToListAsync();
        }

        public async Task<JobPost> GetByIdAsync(int id)
        {
            return await _context.JobPosts.FindAsync(id);
        }

        public async Task<JobPost> CreateAsync(JobPost jobPost)
        {
            _context.JobPosts.Add(jobPost);
            await _context.SaveChangesAsync();
            return jobPost;
        }

        public async Task UpdateAsync(JobPost jobPost)
        {
            _context.JobPosts.Update(jobPost);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var jobPost = await _context.JobPosts.FindAsync(id);
            if (jobPost != null)
            {
                _context.JobPosts.Remove(jobPost);
                await _context.SaveChangesAsync();
            }
        }
    }
}

