using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Nippo2.Data.Helpers;
using Nippo2.Domain.Models.CourseAggregate;
using Nippo2.Domain.Models.User;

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

            entity.Ignore(c => c.Modules);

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

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Nickname).IsUnique();

            entity.HasMany(u => u.UserLogins).WithOne().HasForeignKey(ul => ul.UserId);

            entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(31);
        });

        modelBuilder.Entity<UserLogin>(entity =>
        {
            entity.HasKey(ul => new { ul.LoginProvider, ul.ProviderKey });
            entity.Property(ul => ul.LoginDate).IsRequired();
            entity.Property(ul => ul.IpAddress).HasMaxLength(45); // IPv6
        });
    }
}
