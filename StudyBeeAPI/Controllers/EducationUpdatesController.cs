
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyBeeAPI.Data;
using StudyBeeAPI.Models;

namespace StudyBeeAPI.Controllers
{
    // Handles API operations for educational updates.
    [Route("api/[controller]")]
    [ApiController]
    public class EducationUpdatesController : ControllerBase
    {
        private readonly StudyBeeDbContext _context;

        // Connects the controller to the database.
        public EducationUpdatesController(StudyBeeDbContext context)
        {
            _context = context;
        }

        // GET: api/EducationUpdates
        // Retrieves all educational updates.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EducationUpdate>>> GetEducationUpdates()
        {
            return await _context.EducationUpdates.ToListAsync();
        }

        // GET: api/EducationUpdates/5
        // Retrieves an educational update by ID.
        [HttpGet("{id}")]
        public async Task<ActionResult<EducationUpdate>> GetEducationUpdate(int id)
        {
            var update = await _context.EducationUpdates.FindAsync(id);

            if (update == null)
            {
                return NotFound();
            }

            return update;
        }

        // POST: api/EducationUpdates
        // Creates a new educational update.
        [HttpPost]
        public async Task<ActionResult<EducationUpdate>> PostEducationUpdate(EducationUpdate update)
        {
            _context.EducationUpdates.Add(update);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetEducationUpdate),
                new { id = update.Id },
                update
            );
        }

        // PUT: api/EducationUpdates/5
        // Updates an existing educational update.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEducationUpdate(int id, EducationUpdate update)
        {
            if (id != update.Id)
            {
                return BadRequest();
            }

            _context.Entry(update).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.EducationUpdates.AnyAsync(e => e.Id == id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // DELETE: api/EducationUpdates/5
        // Deletes an educational update.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEducationUpdate(int id)
        {
            var update = await _context.EducationUpdates.FindAsync(id);

            if (update == null)
            {
                return NotFound();
            }

            _context.EducationUpdates.Remove(update);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
