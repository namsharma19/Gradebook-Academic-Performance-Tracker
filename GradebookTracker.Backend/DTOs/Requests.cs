using System.ComponentModel.DataAnnotations;

namespace GradebookTracker.Backend.DTOs
{
    public class RegisterRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "Teacher" or "Student"
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class GradeEntryRequest
    {
        [Required]
        public int StudentId { get; set; }
        [Required]
        public int SubjectId { get; set; }
        [Required]
        public int TermId { get; set; }
        [Required]
        public string AssessmentType { get; set; } // "Exam", "Assignment", "Practical", "Participation"
        [Required]
        [Range(0, 100, ErrorMessage = "Score must be between 0 and 100.")]
        public decimal Score { get; set; }
    }

    public class WeightingRequest
    {
        public string AssessmentType { get; set; }
        public decimal WeightPercentage { get; set; }
    }

    public class SubjectThresholdRequest
    {
        public decimal A_Threshold { get; set; }
        public decimal B_Threshold { get; set; }
        public decimal C_Threshold { get; set; }
        public decimal D_Threshold { get; set; }
        public decimal PassThreshold { get; set; }
    }
}
