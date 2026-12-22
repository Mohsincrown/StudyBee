
namespace StudyBeeAPI.Models
{
    // This class defines the structure of scholarship records.
    public class Scholarship
    {
        // Unique ID for each scholarship.
        public int Id { get; set; }

        // Name or title of the scholarship.
        public string Title { get; set; } = string.Empty;

        // Details and description of the scholarship.
        public string Description { get; set; } = string.Empty;

        // Eligibility requirements for applicants.
        public string Eligibility { get; set; } = string.Empty;

        // Last date to apply for the scholarship.
        public DateTime? Deadline { get; set; }

        // Official website or application link.
        public string OfficialSourceUrl { get; set; } = string.Empty;

        // Indicates whether the scholarship is currently active.
        public bool IsActive { get; set; } = true;

        // Date when the scholarship record was created.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
