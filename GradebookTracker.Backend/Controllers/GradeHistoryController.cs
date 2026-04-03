using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GradebookTracker.Backend.Data;
using GradebookTracker.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GradebookTracker.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Teacher,Admin")]
    public class GradeHistoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GradeHistoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("terms")]
        public async Task<IActionResult> GetTerms()
        {
            var terms = await _context.AcademicTerms
                .OrderByDescending(t => t.StartDate)
                .Take(3)
                .ToListAsync();
            return Ok(terms);
        }

        [HttpGet("query")]
        public async Task<IActionResult> GetHistoricalGrades(
            [FromQuery] int termId,
            [FromQuery] int? subjectId,
            [FromQuery] string studentName)
        {
            var query = _context.GradeEntries
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .Include(g => g.Term)
                .Where(g => g.TermId == termId);

            if (subjectId.HasValue)
                query = query.Where(g => g.SubjectId == subjectId.Value);

            if (!string.IsNullOrEmpty(studentName))
                query = query.Where(g => g.Student.Name.Contains(studentName));

            var results = await query
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync();

            return Ok(results);
        }
    }
}
