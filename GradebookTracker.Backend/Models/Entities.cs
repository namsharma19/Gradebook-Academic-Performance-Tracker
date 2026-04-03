using System;
using System.ComponentModel.DataAnnotations;

namespace GradebookTracker.Backend.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        [Required]
        public string Role { get; set; } // "Teacher" or "Student"
    }

    public class Subject
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public int TeacherId { get; set; }
        public User Teacher { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public decimal A_Threshold { get; set; } = 90;
        public decimal B_Threshold { get; set; } = 80;
        public decimal C_Threshold { get; set; } = 70;
        public decimal D_Threshold { get; set; } = 60;
        public decimal PassThreshold { get; set; } = 60;
    }

    public class StudentSubject
    {
        public int StudentId { get; set; }
        public User Student { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }

    public class AssessmentWeighting
    {
        public int Id { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public int? TermId { get; set; }
        public AcademicTerm Term { get; set; }
        [Required]
        public string AssessmentType { get; set; }
        public decimal WeightPercentage { get; set; }
        public bool IsArchived { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class AcademicTerm
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } // e.g., "Fall 2025", "Spring 2026"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class GradeEntry
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public User Student { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public int? TermId { get; set; }
        public AcademicTerm Term { get; set; }
        [Required]
        public string AssessmentType { get; set; }
        public decimal Score { get; set; } 
        public decimal AppliedWeightPercentage { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class AuditLog
    {
        public int Id { get; set; }
        public string EventType { get; set; } // Create, Edit, Delete, Publish, Correct
        public string ReferenceType { get; set; } // e.g. "GradeEntry"
        public int ReferenceId { get; set; }
        public string OriginalValue { get; set; }
        public string NewValue { get; set; }
        public int ActorId { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
