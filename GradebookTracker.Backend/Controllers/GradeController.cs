using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GradebookTracker.Backend.Data;
using GradebookTracker.Backend.DTOs;
using GradebookTracker.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GradebookTracker.Backend.Services;

namespace GradebookTracker.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GradeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public GradeController(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        private string GetUserRole() => User.FindFirstValue(ClaimTypes.Role);

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost("weightings/{subjectId}")]
        public async Task<IActionResult> SetWeightings(int subjectId, [FromBody] List<WeightingRequest> request, [FromQuery] int? termId)
        {
            var activeTerm = await _context.AcademicTerms.FirstOrDefaultAsync(t => t.IsActive);
            int targetTermId = termId ?? activeTerm?.Id ?? 0;

            if (targetTermId == 0) return BadRequest("Active term not found.");

            if (request.Sum(r => r.WeightPercentage) != 100)
            {
                return BadRequest("Total weightings must equal 100%.");
            }

            if (request.GroupBy(r => r.AssessmentType).Any(g => g.Count() > 1))
            {
                return BadRequest(new { Message = "Duplicate assessment types are not allowed." });
            }

            // Archive only weightings for this term
            var existing = await _context.AssessmentWeightings
                .Where(w => w.SubjectId == subjectId && w.TermId == targetTermId && !w.IsArchived)
                .ToListAsync();

            foreach (var w in existing) w.IsArchived = true;

            foreach (var r in request)
            {
                _context.AssessmentWeightings.Add(new AssessmentWeighting
                {
                    SubjectId = subjectId,
                    TermId = targetTermId,
                    AssessmentType = r.AssessmentType,
                    WeightPercentage = r.WeightPercentage
                });
            }

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Weightings updated successfully" });
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpGet("weightings/{subjectId}")]
        public async Task<IActionResult> GetWeightings(int subjectId, [FromQuery] int? termId)
        {
            var activeTerm = await _context.AcademicTerms.FirstOrDefaultAsync(t => t.IsActive);
            int targetTermId = termId ?? activeTerm?.Id ?? 0;

            var weightings = await _context.AssessmentWeightings
                .Where(w => w.SubjectId == subjectId && w.TermId == targetTermId && !w.IsArchived)
                .ToListAsync();

            var subject = await _context.Subjects.FindAsync(subjectId);
            return Ok(new { weightings, subject, termId = targetTermId });
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPut("thresholds/{subjectId}")]
        public async Task<IActionResult> UpdateSubjectThresholds(int subjectId, [FromBody] SubjectThresholdRequest request)
        {
            var subject = await _context.Subjects.FindAsync(subjectId);
            if (subject == null) return NotFound();

            subject.A_Threshold = request.A_Threshold;
            subject.B_Threshold = request.B_Threshold;
            subject.C_Threshold = request.C_Threshold;
            subject.D_Threshold = request.D_Threshold;
            subject.PassThreshold = request.PassThreshold;

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Thresholds updated successfully." });
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpGet("entries/{subjectId}")]
        public async Task<IActionResult> GetEntries(int subjectId)
        {
            var entries = await _context.GradeEntries
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .Include(g => g.Term)
                .Where(g => g.SubjectId == subjectId)
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync();
            return Ok(entries);
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost("entry")]
        public async Task<IActionResult> CreateGradeEntry([FromBody] GradeEntryRequest request)
        {
            var currentWeighting = await _context.AssessmentWeightings
                .FirstOrDefaultAsync(w => w.SubjectId == request.SubjectId && w.AssessmentType == request.AssessmentType && !w.IsArchived);

            if (currentWeighting == null)
                return BadRequest($"Assessment type '{request.AssessmentType}' is not configured for this subject in the weighting settings.");

            if (request.Score < 0 || request.Score > 100)
                return BadRequest("Score must be between 0 and 100.");

            decimal appliedWeight = currentWeighting.WeightPercentage;

            var activeTerm = await _context.AcademicTerms.FirstOrDefaultAsync(t => t.IsActive);
            if (activeTerm == null && request.TermId <= 0)
                return BadRequest(new { Message = "No active academic term configured." });

            var termId = request.TermId > 0 ? request.TermId : (activeTerm?.Id ?? 0);

            // Prevent duplicate entries for the same Student, Subject, Term, and Assessment
            var existingEntry = await _context.GradeEntries
                .AnyAsync(g => g.StudentId == request.StudentId && 
                               g.SubjectId == request.SubjectId && 
                               g.TermId == termId && 
                               g.AssessmentType == request.AssessmentType);

            if (existingEntry)
                return BadRequest(new { Message = $"A grade entry for this student in '{request.AssessmentType}' already exists for the selected term." });

            var entry = new GradeEntry
            {
                StudentId = request.StudentId,
                SubjectId = request.SubjectId,
                TermId = termId,
                AssessmentType = request.AssessmentType,
                Score = request.Score,
                AppliedWeightPercentage = appliedWeight,
                IsPublished = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.GradeEntries.Add(entry);
            await _context.SaveChangesAsync();

            // Reload with details for UI display
            var result = await _context.GradeEntries
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .Include(g => g.Term)
                .FirstOrDefaultAsync(g => g.Id == entry.Id);

            var audit = new AuditLog
            {
                EventType = "Create",
                ReferenceType = "GradeEntry",
                ReferenceId = entry.Id,
                NewValue = $"Score: {entry.Score}",
                ActorId = GetUserId(),
                Timestamp = DateTime.UtcNow
            };
            _context.AuditLogs.Add(audit);

            await _context.SaveChangesAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPut("entry/{id}")]
        public async Task<IActionResult> UpdateGradeEntry(int id, [FromBody] GradeEntryRequest request)
        {
            var entry = await _context.GradeEntries.FindAsync(id);
            if (entry == null) return NotFound();

            if (request.Score < 0 || request.Score > 100)
                return BadRequest("Score must be between 0 and 100.");

            string originalVal = $"Score: {entry.Score}, Term: {entry.TermId}, Type: {entry.AssessmentType}";
            
            entry.StudentId = request.StudentId;
            entry.SubjectId = request.SubjectId;
            entry.TermId = request.TermId;
            entry.AssessmentType = request.AssessmentType;
            entry.Score = request.Score;
            entry.UpdatedAt = DateTime.UtcNow;

            string newVal = $"Score: {entry.Score}, Term: {entry.TermId}, Type: {entry.AssessmentType}";

            var audit = new AuditLog
            {
                EventType = entry.IsPublished ? "Correct" : "Edit",
                ReferenceType = "GradeEntry",
                ReferenceId = entry.Id,
                OriginalValue = originalVal,
                NewValue = newVal,
                ActorId = GetUserId(),
                Timestamp = DateTime.UtcNow
            };
            _context.AuditLogs.Add(audit);

            await _context.SaveChangesAsync();
            return Ok(entry);
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpDelete("entry/{id}")]
        public async Task<IActionResult> DeleteGradeEntry(int id)
        {
            var entry = await _context.GradeEntries.FindAsync(id);
            if (entry == null) return NotFound();

            _context.GradeEntries.Remove(entry);
            
            var audit = new AuditLog
            {
                EventType = "Delete",
                ReferenceType = "GradeEntry",
                ReferenceId = entry.Id,
                OriginalValue = $"Score: {entry.Score}",
                ActorId = GetUserId(),
                Timestamp = DateTime.UtcNow
            };
            _context.AuditLogs.Add(audit);

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Entry deleted" });
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost("publish/{subjectId}")]
        public async Task<IActionResult> PublishGrades(int subjectId, [FromBody] List<int> entryIds = null)
        {
            var query = _context.GradeEntries
                .Include(g => g.Student)
                .Include(g => g.Subject)
                    .ThenInclude(s => s.Teacher)
                .Include(g => g.Term)
                .Where(g => g.SubjectId == subjectId && !g.IsPublished);

            if (entryIds != null && entryIds.Any())
            {
                query = query.Where(g => entryIds.Contains(g.Id));
            }

            var entries = await query.ToListAsync();
            if (!entries.Any()) return Ok(new { Message = "No new grades to publish." });

            var studentNotifications = entries
                .GroupBy(e => e.StudentId)
                .Select(g => new { 
                    StudentId = g.Key,
                    StudentEmail = g.First().Student.Email, 
                    StudentName = g.First().Student.Name,
                    SubjectName = g.First().Subject.Name,
                    TermName = g.First().Term?.Name,
                    TeacherEmail = g.First().Subject.Teacher?.Email,
                    JustPublished = g.Select(e => new { e.AssessmentType, e.Score }).ToList()
                }).ToList();

            foreach (var entry in entries)
            {
                entry.IsPublished = true;
                entry.UpdatedAt = DateTime.UtcNow;

                _context.AuditLogs.Add(new AuditLog
                {
                    EventType = "Publish",
                    ReferenceType = "GradeEntry",
                    ReferenceId = entry.Id,
                    ActorId = GetUserId(),
                    Timestamp = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            // Send notifications (sequential in this block to handle async DB calls easily)
            foreach (var notify in studentNotifications)
            {
                // Calculate cumulative score for the subject
                var allPublished = await _context.GradeEntries
                    .Where(g => g.StudentId == notify.StudentId && g.SubjectId == subjectId && g.IsPublished)
                    .ToListAsync();
                
                decimal cumulativeScore = 0;
                decimal totalWeight = 0;
                var groups = allPublished.GroupBy(e => e.AssessmentType);
                foreach (var group in groups) {
                    var weight = group.First().AppliedWeightPercentage;
                    cumulativeScore += group.Average(e => e.Score) * (weight / 100m);
                    totalWeight += weight;
                }
                if (totalWeight > 0) cumulativeScore = (cumulativeScore / (totalWeight / 100m));
                
                string rowsHtml = string.Join("", notify.JustPublished.Select(j => 
                    $"<tr><td style='padding: 8px; border-bottom: 1px solid #edf2f7;'>{j.AssessmentType}</td>" +
                    $"<td style='padding: 8px; border-bottom: 1px solid #edf2f7; text-align: right; font-weight: bold;'>{j.Score}%</td></tr>"));

                string body = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 20px auto; padding: 30px; border-radius: 12px; background-color: #f8fafc; border: 1px solid #e2e8f0;'>
                        <h2 style='color: #1a202c; border-bottom: 2px solid #3b82f6; padding-bottom: 10px;'>Grades Published!</h2>
                        <p style='font-size: 16px; color: #4a5568;'>Hello <strong>{notify.StudentName}</strong>,</p>
                        <p style='font-size: 15px; color: #4a5568;'>New grades for <span style='color: #3b82f6; font-weight: bold;'>{notify.SubjectName}</span> ({notify.TermName}) have been published.</p>
                        
                        <table style='width: 100%; border-collapse: collapse; margin: 25px 0; background: white; border-radius: 8px; overflow: hidden; box-shadow: 0 1px 3px rgba(0,0,0,0.1);'>
                            <thead style='background-color: #f1f5f9;'>
                                <tr>
                                    <th style='padding: 12px; text-align: left; font-size: 12px; color: #64748b; text-transform: uppercase;'>Assessment</th>
                                    <th style='padding: 12px; text-align: right; font-size: 12px; color: #64748b; text-transform: uppercase;'>Score</th>
                                </tr>
                            </thead>
                            <tbody>
                                {rowsHtml}
                            </tbody>
                            <tfoot style='background-color: #eff6ff;'>
                                <tr>
                                    <td style='padding: 12px; font-weight: bold; color: #1d4ed8;'>NEW CUMULATIVE MARKS</td>
                                    <td style='padding: 12px; text-align: right; font-weight: 900; color: #1d4ed8; font-size: 18px;'>{Math.Round(cumulativeScore, 2)}%</td>
                                </tr>
                            </tfoot>
                        </table>

                        <div style='margin-top: 30px; text-align: center;'>
                            <a href='#' style='background-color: #3b82f6; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: bold; display: inline-block;'>View Full Report Card</a>
                        </div>

                        <div style='margin-top: 40px; border-top: 1px solid #e2e8f0; padding-top: 20px; font-size: 12px; color: #a0aec0; text-align: center;'>
                            <p>Instructor: {notify.TeacherEmail}</p>
                            <p>&copy; 2026 Academic Management System | RSPL Group</p>
                        </div>
                    </div>";
                
                // Fire and forget email sending to avoid blocking the loop significantly
                _ = Task.Run(async () => await _emailService.SendEmailAsync(notify.StudentEmail, "Academic Results Update", body, notify.TeacherEmail));
            }

            return Ok(new { Message = $"Published {entries.Count} grades and sent detailed notifications." });
        }


        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = GetUserId();
            var role = GetUserRole();

            if (role == "Student")
            {
                var entries = await _context.GradeEntries
                    .Include(g => g.Subject)
                    .Where(g => g.StudentId == userId && g.IsPublished)
                    .ToListAsync();

                var subjects = entries.Select(e => e.SubjectId).Distinct();
                var results = new List<object>();

                var activeWeightings = await _context.AssessmentWeightings
                    .Where(w => !w.IsArchived)
                    .ToListAsync();

                foreach (var sId in subjects)
                {
                    var subjectEntries = entries.Where(e => e.SubjectId == sId).ToList();
                    var subjectData = await _context.Subjects.FindAsync(sId);
                    var subjectWeightings = activeWeightings.Where(w => w.SubjectId == sId).ToList();
                    
                    decimal cumulativeScore = 0;
                    decimal totalWeightWithGrades = 0;
                    var groups = subjectEntries.GroupBy(e => e.AssessmentType);
                    
                    foreach (var group in groups)
                    {
                        var weight = group.First().AppliedWeightPercentage;
                        var avgScore = group.Average(e => e.Score);
                        cumulativeScore += avgScore * (weight / 100m);
                        totalWeightWithGrades += weight;
                    }

                    if (totalWeightWithGrades > 0)
                    {
                        cumulativeScore = (cumulativeScore / (totalWeightWithGrades / 100m));
                    }

                    // Check if all configured assessment types have a grade
                    var enteredTypes = groups.Select(g => g.Key).ToList();
                    var requiredTypes = subjectWeightings.Select(w => w.AssessmentType).ToList();
                    bool isIncomplete = requiredTypes.Any(rt => !enteredTypes.Contains(rt));

                    string CalculateLetter(decimal score, Subject subject) {
                        if (subject == null) return "F";
                        if (score >= subject.A_Threshold) return "A";
                        if (score >= subject.B_Threshold) return "B";
                        if (score >= subject.C_Threshold) return "C";
                        if (score >= subject.D_Threshold) return "D";
                        if (score > 20) return "D"; // Don't give F if total > 20
                        return "F";
                    }

                    results.Add(new
                    {
                        SubjectId = sId,
                        SubjectName = subjectEntries.First().Subject.Name,
                        CumulativeScore = Math.Round(cumulativeScore, 2),
                        LetterGrade = CalculateLetter(cumulativeScore, subjectData),
                        IsPassing = subjectData != null && (cumulativeScore >= subjectData.PassThreshold || cumulativeScore > 20),
                        IsIncomplete = isIncomplete,
                        Entries = subjectEntries.Select(e => new { 
                            e.AssessmentType, 
                            e.Score, 
                            e.AppliedWeightPercentage,
                            LetterGrade = CalculateLetter(e.Score, subjectData)
                        })
                    });
                }

                decimal overallTotal = 0;
                int subjectCount = 0;
                foreach (var result in results)
                {
                    dynamic r = result;
                    overallTotal += (decimal)r.CumulativeScore;
                    subjectCount++;
                }

                decimal overallAverage = subjectCount > 0 ? overallTotal / subjectCount : 0;

                return Ok(new
                {
                    OverallAverage = Math.Round(overallAverage, 2),
                    Subjects = results
                });
            }

            // Admin gets a system-wide overview
            if (role == "Admin" || role == "Teacher")
            {
                var totalStudents = await _context.Users.CountAsync(u => u.Role == "Student");
                var totalEntries = await _context.GradeEntries.CountAsync();
                var totalPublished = await _context.GradeEntries.CountAsync(g => g.IsPublished);
                var totalAuditEvents = await _context.AuditLogs.CountAsync();
                return Ok(new {
                    TotalStudents = totalStudents,
                    TotalGradeEntries = totalEntries,
                    PublishedEntries = totalPublished,
                    AuditEvents = totalAuditEvents,
                    Role = role
                });
            }

            return Forbid();
        }
    }
}
