using Microsoft.EntityFrameworkCore;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public class CourseEnrollmentRepository : ICourseEnrollmentRepository
{
    private readonly AppDbContext _db;

    public CourseEnrollmentRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CourseEnrollment> EnrollAsync(Guid userId, Guid courseId)
    {
        var existingEnrollment = await _db.CourseEnrollments
            .Include(e => e.LessonProgress)
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && !e.IsActive);

        if (existingEnrollment != null)
        {
            var lessonProgressToRemove = existingEnrollment.LessonProgress.ToList();
            _db.LessonProgress.RemoveRange(lessonProgressToRemove);

            existingEnrollment.Reactivate();
            await _db.SaveChangesAsync();
            return existingEnrollment;
        }

        var enrollment = new CourseEnrollment(userId, courseId);
        var result = await _db.CourseEnrollments.AddAsync(enrollment);
        await _db.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<bool> IsEnrolledAsync(Guid userId, Guid courseId)
    {
        return await _db.CourseEnrollments
            .AnyAsync(e => e.UserId == userId && e.CourseId == courseId && e.IsActive);
    }

    public async Task<CourseEnrollment?> GetEnrollmentAsync(Guid userId, Guid courseId)
    {
        return await _db.CourseEnrollments
            .Include(e => e.LessonProgress)
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && e.IsActive);
    }

    public async Task<IEnumerable<CourseEnrollment>> GetUserEnrollmentsAsync(Guid userId)
    {
        var enrollments = await _db.CourseEnrollments
            .Where(e => e.UserId == userId && e.IsActive)
            .ToListAsync();

        foreach (var enrollment in enrollments)
        {
            var lessonProgress = await _db.LessonProgress
                .Where(lp => lp.EnrollmentId == enrollment.Id)
                .ToListAsync();

            var field = typeof(CourseEnrollment).GetProperty("_lessonProgress");
            field?.SetValue(enrollment, lessonProgress);
        }

        return enrollments;
    }

    public async Task<IEnumerable<CourseEnrollment>> GetCourseEnrollmentsAsync(Guid courseId)
    {
        return await _db.CourseEnrollments
            .Where(e => e.CourseId == courseId && e.IsActive)
            .ToListAsync();
    }

    public async Task<int> GetCourseEnrollmentCountAsync(Guid courseId)
    {
        return await _db.CourseEnrollments
            .CountAsync(e => e.CourseId == courseId && e.IsActive);
    }

    public async Task UnenrollAsync(Guid userId, Guid courseId)
    {
        var enrollment = await _db.CourseEnrollments
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && e.IsActive);

        if (enrollment != null)
        {
            enrollment.Unenroll();
            await _db.SaveChangesAsync();
        }
    }

    public async Task<LessonProgress> MarkLessonCompletedAsync(Guid enrollmentId, Guid lessonId)
    {
        var existing = await _db.LessonProgress
            .FirstOrDefaultAsync(lp => lp.EnrollmentId == enrollmentId && lp.LessonId == lessonId);

        if (existing != null)
        {
            existing.MarkCompleted();
            await _db.SaveChangesAsync();
            return existing;
        }

        var lessonProgress = new LessonProgress(enrollmentId, lessonId);
        lessonProgress.MarkCompleted();
        var result = await _db.LessonProgress.AddAsync(lessonProgress);
        await _db.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<IEnumerable<LessonProgress>> GetEnrollmentProgressAsync(Guid enrollmentId)
    {
        return await _db.LessonProgress
            .Where(lp => lp.EnrollmentId == enrollmentId)
            .ToListAsync();
    }

    public async Task<bool> IsLessonCompletedAsync(Guid enrollmentId, Guid lessonId)
    {
        return await _db.LessonProgress
            .AnyAsync(lp => lp.EnrollmentId == enrollmentId && lp.LessonId == lessonId && lp.IsCompleted);
    }
}
