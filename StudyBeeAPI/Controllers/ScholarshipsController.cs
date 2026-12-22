
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyBeeAPI.Data;
using StudyBeeAPI.Models;

namespace StudyBeeAPI.Controllers
{
    // Handles all API operations related to scholarships.
    [Route("api/[controller]")]
    [ApiController]
    public class ScholarshipsController : ControllerBase
    {
        private readonly StudyBeeDbContext _context;

        // Connects this controller with the database context.
        public ScholarshipsController(StudyBeeDbContext context)
        {
            _context = context;
        }

        // GET: api/Scholarships
        // Retrieves all scholarships.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Scholarship>>> GetScholarships()
        {
            return await _context.Scholarships.ToListAsync();
        }

        // GET: api/Scholarships/5
        // Retrieves one scholarship using its ID.
        [HttpGet("{id}")]
        public async Task<ActionResult<Scholarship>> GetScholarship(int id)
        {
            var scholarship = await _context.Scholarships.FindAsync(id);

            if (scholarship == null)
            {
                return NotFound();
            }

            return scholarship;
        }

        // POST: api/Scholarships
        // Adds a new scholarship to the database.
        [HttpPost]
        public async Task<ActionResult<Scholarship>> PostScholarship(Scholarship scholarship)
        {
            _context.Scholarships.Add(scholarship);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetScholarship),
                new { id = scholarship.Id },
                scholarship
            );
        }

        // PUT: api/Scholarships/5
        // Updates an existing scholarship.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutScholarship(int id, Scholarship scholarship)
        {
            if (id != scholarship.Id)
            {
                return BadRequest();
            }

            _context.Entry(scholarship).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Scholarships.AnyAsync(e => e.Id == id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // DELETE: api/Scholarships/5
        // Deletes a scholarship using its ID.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteScholarship(int id)
        {
            var scholarship = await _context.Scholarships.FindAsync(id);

            if (scholarship == null)
            {
                return NotFound();
            }

            _context.Scholarships.Remove(scholarship);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
