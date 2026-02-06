using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nippo2.Data.Extensions;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Course> Courses { get; set; }

    public DbSet<LearningModule> LearningModules { get; set; }

    public DbSet<Lesson> Lessons { get; set; }

    public DbSet<Question> Questions { get; set; }

    public DbSet<TestModule> TestModules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.PrepareEntities();

        base.OnModelCreating(modelBuilder);
    }
}
