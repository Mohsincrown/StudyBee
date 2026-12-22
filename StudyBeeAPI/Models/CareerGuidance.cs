
namespace StudyBeeAPI.Models
{
    // This class stores career guidance resources for students.
    public class CareerGuidance
    {
        // Unique ID for each career guidance record.
        public int Id { get; set; }

        // Title of the career guidance resource.
        public string Title { get; set; } = string.Empty;

        // Detailed information about the career or profession.
        public string Description { get; set; } = string.Empty;

        // Career category, such as Software Engineering or Business.
        public string Category { get; set; } = string.Empty;

        // Skills required for the selected career.
        public string RequiredSkills { get; set; } = string.Empty;

        // Educational qualifications required for this career.
        public string EducationRequirements { get; set; } = string.Empty;

        // Link to additional career guidance resources.
        public string ResourceUrl { get; set; } = string.Empty;

        // Indicates whether this resource is available to students.
        public bool IsActive { get; set; } = true;

        // Date when the career guidance record was created.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
