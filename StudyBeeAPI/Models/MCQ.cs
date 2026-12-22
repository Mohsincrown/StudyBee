
namespace StudyBeeAPI.Models
{
    // This class defines multiple-choice questions for UTP preparation.
    public class MCQ
    {
        // Unique ID for each question.
        public int Id { get; set; }

        // Subject or topic of the question.
        public string Subject { get; set; } = string.Empty;

        // The actual question.
        public string Question { get; set; } = string.Empty;

        // First answer option.
        public string OptionA { get; set; } = string.Empty;

        // Second answer option.
        public string OptionB { get; set; } = string.Empty;

        // Third answer option.
        public string OptionC { get; set; } = string.Empty;

        // Fourth answer option.
        public string OptionD { get; set; } = string.Empty;

        // Correct answer: A, B, C or D.
        public string CorrectAnswer { get; set; } = string.Empty;

        // Explanation of the correct answer.
        public string Explanation { get; set; } = string.Empty;

        // Indicates whether the question is active.
        public bool IsActive { get; set; } = true;
    }
}
