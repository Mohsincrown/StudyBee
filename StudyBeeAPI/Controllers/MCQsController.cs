
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyBeeAPI.Data;
using StudyBeeAPI.Models;

namespace StudyBeeAPI.Controllers
{
    public class MCQResponse
    {
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class MCQAnswerSubmission
    {
        public string Answer { get; set; } = string.Empty;
    }

    public class MCQVerificationResult
    {
        public bool IsCorrect { get; set; }
        public string CorrectAnswer { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
    }

    // Handles CRUD operations for UTP practice MCQs.
    [Route("api/[controller]")]
    [ApiController]
    public class MCQsController : ControllerBase
    {
        private readonly StudyBeeDbContext _context;

        // Connects the controller to the database.
        public MCQsController(StudyBeeDbContext context)
        {
            _context = context;
        }

        // GET: api/MCQs
        // Retrieves all MCQs.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MCQResponse>>> GetMCQs()
        {
            var mcqs = await _context.MCQs
                .Where(mcq => mcq.IsActive)
                .Select(mcq => new MCQResponse
                {
                    Id = mcq.Id,
                    Subject = mcq.Subject,
                    Question = mcq.Question,
                    OptionA = mcq.OptionA,
                    OptionB = mcq.OptionB,
                    OptionC = mcq.OptionC,
                    OptionD = mcq.OptionD,
                    IsActive = mcq.IsActive
                })
                .ToListAsync();

            return mcqs;
        }

        // GET: api/MCQs/5
        // Retrieves an MCQ by ID.
        [HttpGet("{id}")]
        public async Task<ActionResult<MCQResponse>> GetMCQ(int id)
        {
            var mcq = await _context.MCQs.FindAsync(id);

            if (mcq == null)
            {
                return NotFound();
            }

            return new MCQResponse
            {
                Id = mcq.Id,
                Subject = mcq.Subject,
                Question = mcq.Question,
                OptionA = mcq.OptionA,
                OptionB = mcq.OptionB,
                OptionC = mcq.OptionC,
                OptionD = mcq.OptionD,
                IsActive = mcq.IsActive
            };
        }

        // GET: api/MCQs/5/admin
        // Returns answer data for the existing admin editing flow.
        [HttpGet("{id}/admin")]
        public async Task<ActionResult<MCQ>> GetMCQForAdmin(int id)
        {
            var mcq = await _context.MCQs.FindAsync(id);
            return mcq == null ? NotFound() : mcq;
        }

        // POST: api/MCQs/5/verify
        // Checks an answer on the server and returns feedback only after submission.
        [HttpPost("{id}/verify")]
        public async Task<ActionResult<MCQVerificationResult>> VerifyAnswer(int id, MCQAnswerSubmission submission)
        {
            var mcq = await _context.MCQs.FindAsync(id);
            if (mcq == null || !mcq.IsActive)
            {
                return NotFound();
            }

            var selectedAnswer = (submission.Answer ?? string.Empty).Trim().ToUpperInvariant();
            if (selectedAnswer is not ("A" or "B" or "C" or "D"))
            {
                return BadRequest("Answer must be A, B, C, or D.");
            }

            var correctAnswer = mcq.CorrectAnswer.Trim().ToUpperInvariant();
            return new MCQVerificationResult
            {
                IsCorrect = selectedAnswer == correctAnswer,
                CorrectAnswer = correctAnswer,
                Explanation = mcq.Explanation
            };
        }

        // POST: api/MCQs
        // Adds a new MCQ.
        [HttpPost]
        public async Task<ActionResult<MCQ>> PostMCQ(MCQ mcq)
        {
            _context.MCQs.Add(mcq);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetMCQ),
                new { id = mcq.Id },
                mcq
            );
        }

        // PUT: api/MCQs/5
        // Updates an existing MCQ.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMCQ(int id, MCQ mcq)
        {
            if (id != mcq.Id)
            {
                return BadRequest();
            }

            _context.Entry(mcq).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.MCQs.AnyAsync(e => e.Id == id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // DELETE: api/MCQs/5
        // Deletes an MCQ.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMCQ(int id)
        {
            var mcq = await _context.MCQs.FindAsync(id);

            if (mcq == null)
            {
                return NotFound();
            }

            _context.MCQs.Remove(mcq);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
