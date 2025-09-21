using System.ComponentModel.DataAnnotations;

namespace SmartJobPortal.API.Models
{
    public class JobPost
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string JobType { get; set; } = string.Empty; // Full-time, Part-time

        public DateTime Deadline { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public string ExperienceLevel { get; set; } = string.Empty; // Beginner, Mid, Senior

        public string Skills { get; set; } = string.Empty; // C#, SQL, etc.

        public string EmploymentMode { get; set; } = string.Empty; // Remote, On-site, Hybrid

        public string JobCategory { get; set; } = string.Empty; // IT, Marketing, etc.

        public bool IsActive { get; set; } = true; //job hide/show korar jonno

        public int PostedByUserId { get; set; } // Foreign Key in future

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
