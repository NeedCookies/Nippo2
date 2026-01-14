using Microsoft.EntityFrameworkCore;
using Nippo2.Data.Extensions;
using Nippo2.Domain.Models.CourseAggregate;
using Nippo2.Domain.Models.User;

namespace Nippo2.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Course> Courses { get; set; }

    public DbSet<LearningModule> LearningModules { get; set; }

    public DbSet<Lesson> Lessons { get; set; }

    public DbSet<Question> Questions { get; set; }

    public DbSet<TestModule> TestModules { get; set; }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.PrepareEntities();

        base.OnModelCreating(modelBuilder);
    }
}
