using Microsoft.AspNetCore.Mvc;
using SmartJobPortal.API.Interfaces;
using SmartJobPortal.API.Models;

namespace SmartJobPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobPostsController : ControllerBase
    {
        private readonly IJobPostRepository _repository;

        public JobPostsController(IJobPostRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var jobPosts = await _repository.GetAllAsync();
            return Ok(jobPosts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var jobPost = await _repository.GetByIdAsync(id);
            if (jobPost == null)
                return NotFound();

            return Ok(jobPost);
        }

        [HttpPost]
        public async Task<IActionResult> Create(JobPost jobPost)
        {
            var created = await _repository.CreateAsync(jobPost);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, JobPost jobPost)
        {
            if (id != jobPost.Id)
                return BadRequest();

            await _repository.UpdateAsync(jobPost);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
