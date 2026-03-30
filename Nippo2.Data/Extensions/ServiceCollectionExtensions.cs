using Microsoft.Extensions.DependencyInjection;
using Nippo2.Data.Helpers;
using Nippo2.Data.Repositories;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Extensions;

public static class ServiceCollectionExtension
{
    public static void AddDataServices(this IServiceCollection services)
    {
        services
            .AddScoped<SeedDataInitializer>()
            .AddScoped<ICourseRepository, CourseRepository>()
            .AddScoped<ILearningModuleRepository, LearningModuleRepository>()
            .AddScoped<ITestModuleRepository, TestModuleRepository>()
            .AddScoped<ICourseEnrollmentRepository, CourseEnrollmentRepository>()
            .AddScoped<IStandardRepository<Lesson>, LessonRepository>()
            .AddScoped<IStandardRepository<Question>, QuestionRepository>()
            .AddScoped<IQuestionLessonSourceRepository, QuestionLessonSourceRepository>()
            .AddScoped<IVerificationSessionRepository, VerificationSessionRepository>();
    }
}
