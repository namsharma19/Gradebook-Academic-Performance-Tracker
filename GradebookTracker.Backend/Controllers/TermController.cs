using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GradebookTracker.Backend.Data;
using GradebookTracker.Backend.Models;
using Microsoft.AspNetCore.Authorization;

namespace GradebookTracker.Backend.Controllers
{
    [Authorize(Roles = "Teacher,Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class TermController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TermController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AcademicTerm>>> GetTerms()
        {
            return await _context.AcademicTerms
                .OrderByDescending(t => t.StartDate)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<AcademicTerm>> CreateTerm(AcademicTerm term)
        {
            if (await _context.AcademicTerms.AnyAsync(t => t.Name == term.Name))
                return BadRequest(new { Message = "A term with this name already exists." });

            _context.AcademicTerms.Add(term);
            await _context.SaveChangesAsync();
            return Ok(term);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTerm(int id, AcademicTerm term)
        {
            if (id != term.Id) return BadRequest();

            _context.Entry(term).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.AcademicTerms.AnyAsync(t => t.Id == id)) return NotFound();
                throw;
            }

            return Ok(new { Message = "Term updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTerm(int id)
        {
            var term = await _context.AcademicTerms.FindAsync(id);
            if (term == null) return NotFound();

            // Safety check: Don't delete if grades are pinned to this term
            if (await _context.GradeEntries.AnyAsync(g => g.TermId == id))
                return BadRequest(new { Message = "Cannot delete a term that has grade records assigned to it." });

            _context.AcademicTerms.Remove(term);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Term deleted successfully." });
        }
    }
}
