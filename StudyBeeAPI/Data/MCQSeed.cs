using Microsoft.EntityFrameworkCore;
using StudyBeeAPI.Models;

namespace StudyBeeAPI.Data
{
    public static class MCQSeed
    {
        public static async Task SeedAsync(StudyBeeDbContext context)
        {
            if (await context.MCQs.AnyAsync())
            {
                await SeedDemoContentAsync(context);
                return;
            }

            context.MCQs.AddRange(
                new MCQ { Subject = "Mathematics", Question = "What is 12 + 8?", OptionA = "18", OptionB = "20", OptionC = "22", OptionD = "24", CorrectAnswer = "B", Explanation = "12 plus 8 equals 20.", IsActive = true },
                new MCQ { Subject = "Mathematics", Question = "What is 15 x 4?", OptionA = "45", OptionB = "50", OptionC = "60", OptionD = "65", CorrectAnswer = "C", Explanation = "15 multiplied by 4 equals 60.", IsActive = true },
                new MCQ { Subject = "Mathematics", Question = "What is 81 divided by 9?", OptionA = "7", OptionB = "8", OptionC = "9", OptionD = "10", CorrectAnswer = "C", Explanation = "81 divided by 9 equals 9.", IsActive = true },
                new MCQ { Subject = "Mathematics", Question = "What is 25% of 200?", OptionA = "25", OptionB = "40", OptionC = "50", OptionD = "75", CorrectAnswer = "C", Explanation = "25 percent of 200 is 50.", IsActive = true },
                new MCQ { Subject = "Mathematics", Question = "Which number is a prime number?", OptionA = "9", OptionB = "12", OptionC = "17", OptionD = "21", CorrectAnswer = "C", Explanation = "17 has only two factors: 1 and 17.", IsActive = true },
                new MCQ { Subject = "English", Question = "Choose the synonym of \"rapid\".", OptionA = "Slow", OptionB = "Quick", OptionC = "Heavy", OptionD = "Quiet", CorrectAnswer = "B", Explanation = "\"Rapid\" and \"quick\" both mean fast.", IsActive = true },
                new MCQ { Subject = "English", Question = "Which word is spelled correctly?", OptionA = "Accomodate", OptionB = "Acommodate", OptionC = "Accommodate", OptionD = "Accomodat", CorrectAnswer = "C", Explanation = "The correct spelling is \"accommodate\".", IsActive = true },
                new MCQ { Subject = "English", Question = "Choose the antonym of \"generous\".", OptionA = "Kind", OptionB = "Helpful", OptionC = "Selfish", OptionD = "Happy", CorrectAnswer = "C", Explanation = "\"Selfish\" is the opposite of \"generous\".", IsActive = true },
                new MCQ { Subject = "English", Question = "Which sentence is in the past tense?", OptionA = "I walk to school.", OptionB = "I walked to school.", OptionC = "I am walking.", OptionD = "I will walk.", CorrectAnswer = "B", Explanation = "\"Walked\" shows an action completed in the past.", IsActive = true },
                new MCQ { Subject = "English", Question = "What is the plural of \"child\"?", OptionA = "Childs", OptionB = "Childrens", OptionC = "Children", OptionD = "Childer", CorrectAnswer = "C", Explanation = "\"Children\" is the irregular plural of \"child\".", IsActive = true },
                new MCQ { Subject = "Science", Question = "Which planet is known as the Red Planet?", OptionA = "Venus", OptionB = "Mars", OptionC = "Jupiter", OptionD = "Mercury", CorrectAnswer = "B", Explanation = "Mars appears red because of iron oxide on its surface.", IsActive = true },
                new MCQ { Subject = "Science", Question = "What gas do plants absorb during photosynthesis?", OptionA = "Oxygen", OptionB = "Nitrogen", OptionC = "Carbon dioxide", OptionD = "Hydrogen", CorrectAnswer = "C", Explanation = "Plants absorb carbon dioxide and release oxygen.", IsActive = true },
                new MCQ { Subject = "Science", Question = "What is the boiling point of water at sea level?", OptionA = "50°C", OptionB = "75°C", OptionC = "100°C", OptionD = "125°C", CorrectAnswer = "C", Explanation = "Pure water boils at 100°C at standard atmospheric pressure.", IsActive = true },
                new MCQ { Subject = "Science", Question = "Which organ pumps blood through the body?", OptionA = "Lungs", OptionB = "Brain", OptionC = "Heart", OptionD = "Kidney", CorrectAnswer = "C", Explanation = "The heart pumps blood through the circulatory system.", IsActive = true },
                new MCQ { Subject = "Science", Question = "Which is the largest organ in the human body?", OptionA = "Heart", OptionB = "Skin", OptionC = "Liver", OptionD = "Lungs", CorrectAnswer = "B", Explanation = "The skin is the largest organ in the human body.", IsActive = true },
                new MCQ { Subject = "General Knowledge", Question = "What is the capital of Pakistan?", OptionA = "Lahore", OptionB = "Karachi", OptionC = "Islamabad", OptionD = "Peshawar", CorrectAnswer = "C", Explanation = "Islamabad is the capital of Pakistan.", IsActive = true },
                new MCQ { Subject = "General Knowledge", Question = "How many continents are there?", OptionA = "5", OptionB = "6", OptionC = "7", OptionD = "8", CorrectAnswer = "C", Explanation = "There are seven continents.", IsActive = true },
                new MCQ { Subject = "General Knowledge", Question = "Which ocean is the largest?", OptionA = "Atlantic Ocean", OptionB = "Indian Ocean", OptionC = "Arctic Ocean", OptionD = "Pacific Ocean", CorrectAnswer = "D", Explanation = "The Pacific Ocean is the largest ocean.", IsActive = true },
                new MCQ { Subject = "General Knowledge", Question = "Who wrote the national anthem of Pakistan?", OptionA = "Allama Iqbal", OptionB = "Hafeez Jalandhari", OptionC = "Faiz Ahmed Faiz", OptionD = "Ahmed Faraz", CorrectAnswer = "B", Explanation = "Hafeez Jalandhari wrote the lyrics of Pakistan's national anthem.", IsActive = true },
                new MCQ { Subject = "General Knowledge", Question = "How many days are in a leap year?", OptionA = "365", OptionB = "366", OptionC = "367", OptionD = "364", CorrectAnswer = "B", Explanation = "A leap year contains 366 days.", IsActive = true }
            );

            await context.SaveChangesAsync();
            await SeedDemoContentAsync(context);
        }

        private static async Task SeedDemoContentAsync(StudyBeeDbContext context)
        {
            var updates = new[]
            {
                new EducationUpdate
                {
                    Title = "DEMO: University Admissions Application Checklist",
                    Description = "Sample guidance only: prepare a list of required documents, review each institution's published instructions, and track application steps. This is not a real admissions announcement.",
                    Category = "Admissions",
                    SourceUrl = string.Empty,
                    PublishedAt = DateTime.UtcNow.AddDays(-1),
                    IsActive = true
                },
                new EducationUpdate
                {
                    Title = "DEMO: Building a Consistent Study Routine",
                    Description = "Sample study tip: break large topics into short sessions, set specific goals, and review notes regularly. This is demonstration content, not an official education update.",
                    Category = "Study Tips",
                    SourceUrl = string.Empty,
                    PublishedAt = DateTime.UtcNow.AddDays(-2),
                    IsActive = true
                },
                new EducationUpdate
                {
                    Title = "DEMO: Preparing a Revision Plan for Exams",
                    Description = "Sample exam guidance: list the topics you need to cover, schedule practice, and leave time to revisit difficult material. No real exam dates or institution are referenced.",
                    Category = "Exams",
                    SourceUrl = string.Empty,
                    PublishedAt = DateTime.UtcNow.AddDays(-3),
                    IsActive = true
                },
                new EducationUpdate
                {
                    Title = "DEMO: Using Digital Tools for Learning",
                    Description = "Sample technology note: use trusted learning tools to organize references, collaborate on study tasks, and protect your account information. This is fictional demonstration content.",
                    Category = "Technology",
                    SourceUrl = string.Empty,
                    PublishedAt = DateTime.UtcNow.AddDays(-4),
                    IsActive = true
                },
                new EducationUpdate
                {
                    Title = "DEMO: Reviewing University Application Requirements",
                    Description = "Sample admissions reminder: requirements vary by institution and program, so applicants should verify details using the institution's own published information. This is not a real deadline or announcement.",
                    Category = "Admissions",
                    SourceUrl = string.Empty,
                    PublishedAt = DateTime.UtcNow.AddDays(-5),
                    IsActive = true
                }
            };

            var existingUpdateTitles = (await context.EducationUpdates
                .Select(update => update.Title)
                .ToListAsync())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            context.EducationUpdates.AddRange(updates.Where(update => !existingUpdateTitles.Contains(update.Title)));

            const string scholarshipLabel = "DEMO – NOT A REAL SCHOLARSHIP";
            const string scholarshipDisclaimer =
                "DEMO – NOT A REAL SCHOLARSHIP. This fictional sample is for display and testing only; it is not an actual award, organization, or open opportunity. Sample application information: there is no real application for this demo record. Always verify any real opportunity through the provider's official channels.";

            var scholarships = new[]
            {
                new Scholarship
                {
                    Title = $"{scholarshipLabel}: Sample STEM Student Award",
                    Description = $"{scholarshipDisclaimer} This example demonstrates a scholarship listing for students interested in science, technology, engineering, or mathematics.",
                    Eligibility = "Demo text only: intended to illustrate an eligibility field; no real applicants or award are associated with this record.",
                    Deadline = null,
                    OfficialSourceUrl = string.Empty,
                    IsActive = true
                },
                new Scholarship
                {
                    Title = $"{scholarshipLabel}: Sample Undergraduate Learning Grant",
                    Description = $"{scholarshipDisclaimer} This example demonstrates a listing that could describe support for undergraduate study.",
                    Eligibility = "Demo text only: an example eligibility description for interface testing, not a real requirement.",
                    Deadline = null,
                    OfficialSourceUrl = string.Empty,
                    IsActive = true
                },
                new Scholarship
                {
                    Title = $"{scholarshipLabel}: Sample Women in Technology Award",
                    Description = $"{scholarshipDisclaimer} This example demonstrates a listing about supporting participation in technology fields.",
                    Eligibility = "Demo text only: fictional eligibility wording; no organization or real selection process exists.",
                    Deadline = null,
                    OfficialSourceUrl = string.Empty,
                    IsActive = true
                },
                new Scholarship
                {
                    Title = $"{scholarshipLabel}: Sample Research Project Grant",
                    Description = $"{scholarshipDisclaimer} This example demonstrates a listing for a hypothetical student research project grant.",
                    Eligibility = "Demo text only: a placeholder example for students interested in research; it is not a genuine qualification.",
                    Deadline = null,
                    OfficialSourceUrl = string.Empty,
                    IsActive = true
                },
                new Scholarship
                {
                    Title = $"{scholarshipLabel}: Sample Community Learning Bursary",
                    Description = $"{scholarshipDisclaimer} This example demonstrates a listing for hypothetical educational support based on community learning.",
                    Eligibility = "Demo text only: this placeholder does not define real eligibility or represent a real bursary.",
                    Deadline = null,
                    OfficialSourceUrl = string.Empty,
                    IsActive = true
                }
            };

            var existingScholarshipTitles = (await context.Scholarships
                .Select(scholarship => scholarship.Title)
                .ToListAsync())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            context.Scholarships.AddRange(scholarships.Where(scholarship => !existingScholarshipTitles.Contains(scholarship.Title)));

            var careers = new[]
            {
                new CareerGuidance
                {
                    Title = "DEMO Career Guide: Software Engineering",
                    Description = "Sample career guidance: software engineers design, build, test, and maintain software. Explore programming fundamentals and small projects to learn whether this path interests you.",
                    Category = "Software Engineering",
                    RequiredSkills = "Sample skills: programming fundamentals, problem solving, testing, collaboration, and version control.",
                    EducationRequirements = "Requirements vary by role. Relevant degrees, vocational study, and demonstrated project experience may all be considered by employers.",
                    ResourceUrl = string.Empty,
                    IsActive = true
                },
                new CareerGuidance
                {
                    Title = "DEMO Career Guide: Web Development",
                    Description = "Sample career guidance: web developers create and maintain websites and web applications. Practice by building accessible pages and learning how browser and server code work together.",
                    Category = "Web Development",
                    RequiredSkills = "Sample skills: HTML, CSS, JavaScript, accessibility, debugging, and API basics.",
                    EducationRequirements = "There is no single route; relevant coursework, structured training, and a portfolio of projects can help demonstrate skills.",
                    ResourceUrl = string.Empty,
                    IsActive = true
                },
                new CareerGuidance
                {
                    Title = "DEMO Career Guide: Artificial Intelligence",
                    Description = "Sample career guidance: AI roles can involve building, evaluating, or applying computational models. Start with mathematics, programming, and careful evaluation of data and model results.",
                    Category = "Artificial Intelligence",
                    RequiredSkills = "Sample skills: Python, statistics, linear algebra, data handling, experimentation, and responsible AI concepts.",
                    EducationRequirements = "Relevant study may include computer science, mathematics, statistics, or related fields; role requirements differ.",
                    ResourceUrl = string.Empty,
                    IsActive = true
                },
                new CareerGuidance
                {
                    Title = "DEMO Career Guide: Cybersecurity",
                    Description = "Sample career guidance: cybersecurity professionals help identify risks and protect systems and information. Learn networking and operating-system fundamentals in authorized practice environments.",
                    Category = "Cybersecurity",
                    RequiredSkills = "Sample skills: networking, operating systems, scripting, analytical thinking, documentation, and security fundamentals.",
                    EducationRequirements = "Requirements differ across roles; relevant education, practical labs, and recognized training can support preparation.",
                    ResourceUrl = string.Empty,
                    IsActive = true
                },
                new CareerGuidance
                {
                    Title = "DEMO Career Guide: Freelancing",
                    Description = "Sample career guidance: freelancers provide services independently, manage client communication, define project scope, and organize their work and finances.",
                    Category = "Freelancing",
                    RequiredSkills = "Sample skills: a marketable service, communication, estimating, time management, negotiation, and record keeping.",
                    EducationRequirements = "Formal qualifications depend on the service; a portfolio and evidence of relevant skills are often useful.",
                    ResourceUrl = string.Empty,
                    IsActive = true
                }
            };

            var existingCareerTitles = (await context.CareerGuidances
                .Select(career => career.Title)
                .ToListAsync())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            context.CareerGuidances.AddRange(careers.Where(career => !existingCareerTitles.Contains(career.Title)));

            await context.SaveChangesAsync();
        }
    }
}
