
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyBeeAPI.Data;
using StudyBeeAPI.Models;

namespace StudyBeeAPI.Controllers
{
    // Handles CRUD operations for career guidance resources.
    [Route("api/[controller]")]
    [ApiController]
    public class CareerGuidancesController : ControllerBase
    {
        private readonly StudyBeeDbContext _context;

        // Connects the controller to the database.
        public CareerGuidancesController(StudyBeeDbContext context)
        {
            _context = context;
        }

        // GET: api/CareerGuidances
        // Retrieves all career guidance resources.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CareerGuidance>>> GetCareerGuidances()
        {
            return await _context.CareerGuidances.ToListAsync();
        }

        // GET: api/CareerGuidances/5
        // Retrieves a career guidance resource by ID.
        [HttpGet("{id}")]
        public async Task<ActionResult<CareerGuidance>> GetCareerGuidance(int id)
        {
            var career = await _context.CareerGuidances.FindAsync(id);

            if (career == null)
                return NotFound();

            return career;
        }

        // POST: api/CareerGuidances
        // Adds a new career guidance resource.
        [HttpPost]
        public async Task<ActionResult<CareerGuidance>> PostCareerGuidance(CareerGuidance career)
        {
            _context.CareerGuidances.Add(career);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetCareerGuidance),
                new { id = career.Id },
                career
            );
        }

        // PUT: api/CareerGuidances/5
        // Updates an existing career guidance resource.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCareerGuidance(int id, CareerGuidance career)
        {
            if (id != career.Id)
                return BadRequest();

            _context.Entry(career).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.CareerGuidances.AnyAsync(e => e.Id == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        // DELETE: api/CareerGuidances/5
        // Deletes a career guidance resource.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCareerGuidance(int id)
        {
            var career = await _context.CareerGuidances.FindAsync(id);

            if (career == null)
                return NotFound();

            _context.CareerGuidances.Remove(career);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
