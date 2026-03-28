namespace Nippo2.Web.DTOs.Course;

public record TestModuleProgressDto(Guid QuestionId, int TotalAttempts, int CorrectAnswers, int IncorrectAnswers);
