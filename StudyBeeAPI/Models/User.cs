
namespace StudyBeeAPI.Models
{
    // This class defines the structure of a Study Bee user.
    public class User
    {
        // Unique ID for each user.
        public int Id { get; set; }

        // User's full name.
        public string FullName { get; set; } = string.Empty;

        // User's email address.
        public string Email { get; set; } = string.Empty;

        // Securely stored password hash.
        public string PasswordHash { get; set; } = string.Empty;

        // User's account role, such as Student or Admin.
        public string Role { get; set; } = "Student";
    }
}
