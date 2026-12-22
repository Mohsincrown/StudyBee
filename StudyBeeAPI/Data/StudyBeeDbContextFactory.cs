using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StudyBeeAPI.Data
{
    public class StudyBeeDbContextFactory : IDesignTimeDbContextFactory<StudyBeeDbContext>
    {
        public StudyBeeDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<StudyBeeDbContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=StudyBeeDb;Trusted_Connection=True;TrustServerCertificate=True;")
                .Options;
            return new StudyBeeDbContext(options);
        }
    }
}
