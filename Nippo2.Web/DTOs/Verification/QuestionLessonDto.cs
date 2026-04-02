namespace Nippo2.Web.DTOs.Verification;

public record QuestionLessonLinkDto(Guid LessonId, string LessonName, string TextPreview);

public sealed record GetQuestionLessonsResponse(Guid QuestionId, List<QuestionLessonLinkDto> Lessons);

public sealed record UpdateQuestionLessonsRequest(List<Guid> LessonIds);
