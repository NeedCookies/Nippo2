using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Nippo2.Data.Helpers;
using Nippo2.Domain.Models.CourseAggregate;
using Nippo2.Domain.Models.User;
using Nippo2.Domain.Models.VerificationSessionAggregate;

namespace Nippo2.Data.Extensions;

public static class ModelBuilderExtension
{
    public static void PrepareEntities(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BaseEntity>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.UseTpcMappingStrategy();
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(255);

            entity.Property(c => c.IsPublished).HasDefaultValue(false);

            entity.Ignore(c => c.Modules);

            entity.HasOne(c => c.Author).WithOne().HasForeignKey<Course>(c => c.AuthorId);

            entity.Metadata.FindNavigation(nameof(Course.Modules))?.SetPropertyAccessMode(PropertyAccessMode.Field);

            entity
                .Property<Dictionary<Guid, int>>("_modulesOrder")
                .HasColumnName("ModuleOrder")
                .HasConversion(
                    dict => JsonSerializer.Serialize(dict, JsonSerializerOptions.Default),
                    json =>
                        JsonSerializer.Deserialize<Dictionary<Guid, int>>(json, JsonSerializerOptions.Default) ?? new()
                )
                .HasColumnType("jsonb")
                .Metadata.SetValueComparer(default(DictionaryGuidIntComparer));
        });

        modelBuilder.Entity<ModuleBase>(entity =>
        {
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);

            entity.Property(e => e.Type).HasConversion<string>().IsRequired().HasMaxLength(50);

            entity
                .HasOne(m => m.Course)
                .WithMany(c => c.Modules)
                .HasForeignKey(m => m.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Игнорируем вычисляемое свойство
            entity.Ignore(m => m.ModuleOrderNumber);

            entity
                .Property<Dictionary<Guid, int>>("_innerItemsOrder")
                .HasColumnName("InnerItemsOrder")
                .HasConversion(
                    dict => JsonSerializer.Serialize(dict, JsonSerializerOptions.Default),
                    json =>
                        JsonSerializer.Deserialize<Dictionary<Guid, int>>(json, JsonSerializerOptions.Default) ?? new()
                )
                .HasColumnType("jsonb")
                .Metadata.SetValueComparer(default(DictionaryGuidIntComparer));
        });

        modelBuilder.Entity<LearningModule>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(255);

            entity
                .HasMany(c => c.Lessons)
                .WithOne(l => l.LearningModule)
                .HasForeignKey(l => l.LearningModuleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            // Игнорируем вычисляемое свойство
            entity.Ignore(l => l.OrderNumber);

            // JSON списки для URL
            entity
                .Property(l => l.ImageUrls)
                .HasConversion(
                    urls => JsonSerializer.Serialize(urls, JsonSerializerOptions.Default),
                    json => JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default) ?? new()
                )
                .HasColumnType("jsonb")
                .Metadata.SetValueComparer(default(ListStringComparer));

            entity
                .Property(l => l.VideoUrls)
                .HasConversion(
                    urls => JsonSerializer.Serialize(urls, JsonSerializerOptions.Default),
                    json => JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default) ?? new()
                )
                .HasColumnType("jsonb")
                .Metadata.SetValueComparer(default(ListStringComparer));
        });

        modelBuilder.Entity<TestModule>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(255);

            entity
                .HasMany(t => t.Questions)
                .WithOne(q => q.TestModule)
                .HasForeignKey(q => q.TestModuleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.Ignore(q => q.OrderNumber);
        });

        modelBuilder.Entity<CourseEnrollment>(entity =>
        {
            entity.HasOne(e => e.Course).WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);

            entity.Ignore(e => e.LessonProgress);

            entity.HasIndex(e => new { e.UserId, e.CourseId }).IsUnique();
        });

        modelBuilder.Entity<LessonProgress>(entity =>
        {
            entity
                .HasOne(lp => lp.Enrollment)
                .WithMany(e => e.LessonProgress)
                .HasForeignKey(lp => lp.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(lp => lp.Lesson).WithMany().HasForeignKey(lp => lp.LessonId).OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(lp => new { lp.EnrollmentId, lp.LessonId }).IsUnique();
        });

        modelBuilder.Entity<QuestionAttempt>(entity =>
        {
            entity
                .HasOne(qa => qa.Enrollment)
                .WithMany()
                .HasForeignKey(qa => qa.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(qa => qa.Question)
                .WithMany()
                .HasForeignKey(qa => qa.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.Property(u => u.Id).HasColumnType("varchar(36)");

            entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(31);
        });

        modelBuilder.Entity<IdentityRole<Guid>>(entity =>
        {
            entity.Property(r => r.Id).HasColumnType("varchar(36)");
        });

        modelBuilder.Entity<QuestionLessonSource>(entity =>
        {
            entity
                .HasOne(s => s.Question)
                .WithMany()
                .HasForeignKey(s => s.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(s => s.Lesson)
                .WithMany()
                .HasForeignKey(s => s.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(s => new { s.QuestionId, s.LessonId }).IsUnique();
        });

        modelBuilder.Entity<VerificationSession>(entity =>
        {
            entity.Property(s => s.Difficulty).HasMaxLength(50);
            entity.Property(s => s.Status).HasConversion<string>().HasMaxLength(50);

            entity.Ignore(s => s.GeneratedQuestions);
        });

        modelBuilder.Entity<GeneratedQuestion>(entity =>
        {
            entity
                .Property(q => q.ExpectedKeywords)
                .HasConversion(
                    list => JsonSerializer.Serialize(list, JsonSerializerOptions.Default),
                    json => JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default) ?? new()
                )
                .HasColumnType("jsonb")
                .Metadata.SetValueComparer(default(ListStringComparer));

            entity.Property(q => q.Difficulty).HasMaxLength(50);
            entity.Property(q => q.FocusArea).HasMaxLength(50);

            entity
                .HasOne(q => q.Session)
                .WithMany()
                .HasForeignKey(q => q.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
