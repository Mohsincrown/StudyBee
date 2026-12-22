
namespace StudyBeeAPI.Models
{
    // This class defines educational updates published on Study Bee.
    public class EducationUpdate
    {
        // Unique ID for each educational update.
        public int Id { get; set; }

        // Title of the educational update.
        public string Title { get; set; } = string.Empty;

        // Details about the update.
        public string Description { get; set; } = string.Empty;

        // Category such as Admissions, Education News or Exams.
        public string Category { get; set; } = string.Empty;

        // Official source link for verification.
        public string SourceUrl { get; set; } = string.Empty;

        // Date when the update was published.
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

        // Indicates whether this update is visible to users.
        public bool IsActive { get; set; } = true;
    }
}
