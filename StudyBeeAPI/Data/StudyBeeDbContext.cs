
using Microsoft.EntityFrameworkCore;
using StudyBeeAPI.Models;

namespace StudyBeeAPI.Data
{
    // This class connects Study Bee models with the SQL Server database.
    public class StudyBeeDbContext : DbContext
    {
        // Constructor passes database configuration to the parent DbContext.
        public StudyBeeDbContext(DbContextOptions<StudyBeeDbContext> options)
            : base(options)
        {
        }

        // Database table for student and admin accounts.
        public DbSet<User> Users { get; set; }

        // Database table for scholarship information.
        public DbSet<Scholarship> Scholarships { get; set; }

        // Database table for educational updates.
        public DbSet<EducationUpdate> EducationUpdates { get; set; }

        // Database table for UTP practice questions.
        public DbSet<MCQ> MCQs { get; set; }

        // Database table for career guidance resources.
        public DbSet<CareerGuidance> CareerGuidances { get; set; }
    }
}
