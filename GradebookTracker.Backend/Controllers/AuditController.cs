using System;
using System.Linq;
using System.Threading.Tasks;
using GradebookTracker.Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GradebookTracker.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Teacher")]  // Accessible to both Admins and Teachers
    public class AuditController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuditController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Queryable, read-only audit log. Admin eyes only.
        /// Supports filtering by eventType, referenceType, referenceId, subjectId, studentId, and date range.
        /// </summary>
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs(
            [FromQuery] string eventType,
            [FromQuery] string referenceType,
            [FromQuery] int? referenceId,
            [FromQuery] int? studentId,
            [FromQuery] int? subjectId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrEmpty(eventType))
                query = query.Where(a => a.EventType == eventType);

            if (!string.IsNullOrEmpty(referenceType))
                query = query.Where(a => a.ReferenceType == referenceType);

            if (referenceId.HasValue)
                query = query.Where(a => a.ReferenceId == referenceId.Value);

            if (startDate.HasValue)
                query = query.Where(a => a.Timestamp >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.Timestamp <= endDate.Value.AddDays(1));

            // Filter by student or subject by searching across different reference types
            if (studentId.HasValue || subjectId.HasValue)
            {
                var gradeEntryIds = await _context.GradeEntries
                    .Where(g => (!studentId.HasValue || g.StudentId == studentId.Value) &&
                                (!subjectId.HasValue || g.SubjectId == subjectId.Value))
                    .Select(g => g.Id)
                    .ToListAsync();

                query = query.Where(a => 
                    (a.ReferenceType == "GradeEntry" && gradeEntryIds.Contains(a.ReferenceId)) ||
                    (subjectId.HasValue && a.ReferenceType == "Subject" && a.ReferenceId == subjectId.Value) ||
                    (studentId.HasValue && a.ReferenceType == "Student" && a.ReferenceId == studentId.Value)
                );
            }

            var totalCount = await query.CountAsync();
            var logs = await query
                .OrderByDescending(a => a.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new {
                totalCount,
                page,
                pageSize,
                data = logs
            });
        }

        /// <summary>
        /// Summary statistics for the admin dashboard.
        /// </summary>
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var total = await _context.AuditLogs.CountAsync();
            var byType = await _context.AuditLogs
                .GroupBy(a => a.EventType)
                .Select(g => new { EventType = g.Key, Count = g.Count() })
                .ToListAsync();

            var last7Days = await _context.AuditLogs
                .Where(a => a.Timestamp >= DateTime.UtcNow.AddDays(-7))
                .CountAsync();

            return Ok(new { total, byType, last7Days });
        }
    }
}
