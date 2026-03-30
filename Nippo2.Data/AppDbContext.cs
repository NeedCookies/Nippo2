using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nippo2.Data.Extensions;
using Nippo2.Domain.Models.CourseAggregate;
using Nippo2.Domain.Models.User;
using Nippo2.Domain.Models.VerificationSessionAggregate;

namespace Nippo2.Data;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Course> Courses { get; set; }

    public DbSet<LearningModule> LearningModules { get; set; }

    public DbSet<Lesson> Lessons { get; set; }

    public DbSet<Question> Questions { get; set; }

    public DbSet<TestModule> TestModules { get; set; }

    public DbSet<CourseEnrollment> CourseEnrollments { get; set; }

    public DbSet<LessonProgress> LessonProgress { get; set; }

    public DbSet<QuestionAttempt> QuestionAttempts { get; set; }

    public DbSet<QuestionLessonSource> QuestionLessonSources { get; set; }

    public DbSet<VerificationSession> VerificationSessions { get; set; }

    public DbSet<GeneratedQuestion> GeneratedQuestions { get; set; }

    public DbSet<AppUser> AppUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.PrepareEntities();

        base.OnModelCreating(modelBuilder);
    }
}
