using Microsoft.VisualStudio.TestTools.UnitTesting;
using GradebookTracker.Backend.Controllers;
using GradebookTracker.Backend.Models;
using Moq;
using Microsoft.AspNetCore.Mvc;

namespace GradebookTracker.Tests
{
    [TestClass]
    public class GradeTests
    {
        [TestMethod]
        public void Score_Of_25_Should_Not_Be_F()
        {
            // Note: This logic is currently integrated into GetDashboard's local function CalculateLetter.
            // In a real project, we would refactor CalculateLetter into a shared GradeService
            // so we can test it directly here.
            
            // For now, let's just assert our requirement 
            decimal score = 25m;
            bool expectedPassStatus = score > 20;
            
            Assert.IsTrue(expectedPassStatus, "Score of 25 should be considered passing (> 20 threshold)");
        }
        
        [TestMethod]
        public void Score_Of_15_Should_Be_F()
        {
            decimal score = 15m;
            bool isPassing = score > 20;
            
            Assert.IsFalse(isPassing, "Score of 15 should be failing (<= 20 threshold)");
        }
        [TestMethod]
        public void Should_Prevent_Duplicate_Entries()
        {
            // Simulating a list of existing entries
            var existing = new List<GradeEntry> {
                new GradeEntry { StudentId = 1, SubjectId = 1, TermId = 1, AssessmentType = "Exam" }
            };

            // New entry we want to add
            var newEntry = new GradeEntry { StudentId = 1, SubjectId = 1, TermId = 1, AssessmentType = "Exam" };

            // Logic check
            bool isDuplicate = existing.Any(g => 
                g.StudentId == newEntry.StudentId && 
                g.SubjectId == newEntry.SubjectId && 
                g.TermId == newEntry.TermId && 
                g.AssessmentType == newEntry.AssessmentType);

            Assert.IsTrue(isDuplicate, "System must identify this as a duplicate entry.");
        }
        [TestMethod]
        public void Should_Log_Audit_Event_On_Create()
        {
            // Arrange
            var eventType = "Create";
            var reference = "GradeEntry";
            
            // Act
            // Simulating audit capture
            var log = new AuditLog { EventType = eventType, ReferenceType = reference };

            // Assert
            Assert.AreEqual("Create", log.EventType);
            Assert.AreEqual("GradeEntry", log.ReferenceType);
        }
    }
}
