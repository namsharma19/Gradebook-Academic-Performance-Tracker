using Microsoft.EntityFrameworkCore;
using GradebookTracker.Backend.Models;

namespace GradebookTracker.Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<StudentSubject> StudentSubjects { get; set; }
        public DbSet<AssessmentWeighting> AssessmentWeightings { get; set; }
        public DbSet<GradeEntry> GradeEntries { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<AcademicTerm> AcademicTerms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AcademicTerm>().HasData(
                new AcademicTerm { Id = 1, Name = "Fall 2025", StartDate = new DateTime(2025, 9, 1), EndDate = new DateTime(2025, 12, 20), IsActive = false },
                new AcademicTerm { Id = 2, Name = "Spring 2026", StartDate = new DateTime(2026, 1, 10), EndDate = new DateTime(2026, 5, 30), IsActive = false },
                new AcademicTerm { Id = 3, Name = "Fall 2026", StartDate = new DateTime(2026, 9, 1), EndDate = new DateTime(2026, 12, 20), IsActive = true }
            );

            modelBuilder.Entity<Subject>().HasData(
                new Subject { Id = 1, Name = "Mathematics", TeacherId = 1, CreatedAt = new DateTime(2026, 1, 1) },
                new Subject { Id = 2, Name = "Science", TeacherId = 1, CreatedAt = new DateTime(2026, 1, 1) },
                new Subject { Id = 3, Name = "History", TeacherId = 1, CreatedAt = new DateTime(2026, 1, 1) },
                new Subject { Id = 4, Name = "English Literature", TeacherId = 1, CreatedAt = new DateTime(2026, 1, 1) }
            );

            modelBuilder.Entity<AssessmentWeighting>()
                .Property(a => a.WeightPercentage)
                .HasPrecision(5, 2);

            modelBuilder.Entity<GradeEntry>()
                .Property(g => g.Score)
                .HasPrecision(5, 2);

            modelBuilder.Entity<GradeEntry>()
                .Property(g => g.AppliedWeightPercentage)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Subject>().Property(s => s.A_Threshold).HasPrecision(5, 2);
            modelBuilder.Entity<Subject>().Property(s => s.B_Threshold).HasPrecision(5, 2);
            modelBuilder.Entity<Subject>().Property(s => s.C_Threshold).HasPrecision(5, 2);
            modelBuilder.Entity<Subject>().Property(s => s.D_Threshold).HasPrecision(5, 2);
            modelBuilder.Entity<Subject>().Property(s => s.PassThreshold).HasPrecision(5, 2);

            modelBuilder.Entity<StudentSubject>()
                .HasKey(ss => new { ss.StudentId, ss.SubjectId });

            modelBuilder.Entity<StudentSubject>()
                .HasOne(ss => ss.Student)
                .WithMany()
                .HasForeignKey(ss => ss.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentSubject>()
                .HasOne(ss => ss.Subject)
                .WithMany()
                .HasForeignKey(ss => ss.SubjectId)
                .OnDelete(DeleteBehavior.NoAction);
                
            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Teacher)
                .WithMany()
                .HasForeignKey(s => s.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);
                
            modelBuilder.Entity<GradeEntry>()
                .HasOne(g => g.Student)
                .WithMany()
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.NoAction);
                
            modelBuilder.Entity<GradeEntry>()
                .HasOne(g => g.Subject)
                .WithMany()
                .HasForeignKey(g => g.SubjectId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
