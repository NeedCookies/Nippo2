import { useState, useEffect } from 'react';
import { testModulesService } from '../../../shared/api/services';
import { coursesService } from '../../../shared/api/courses.service';
import {
  IconLink,
  IconPlus,
  IconTrash,
  IconChevronDown,
  IconChevronRight,
  IconBook,
} from '@tabler/icons-react';
import type { LessonDto, QuestionLessonLinkDto } from '../../../shared/types';

interface QuestionLessonsEditorProps {
  courseId: string;
  moduleId: string;
  questionId: string;
}

export const QuestionLessonsEditor = ({
  courseId,
  moduleId,
  questionId,
}: QuestionLessonsEditorProps) => {
  const [isOpen, setIsOpen] = useState(false);
  const [linkedLessons, setLinkedLessons] = useState<QuestionLessonLinkDto[]>([]);
  const [availableLessons, setAvailableLessons] = useState<LessonDto[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [isSaving, setIsSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isOpen && linkedLessons.length === 0) {
      loadData();
    }
  }, [isOpen]);

  const loadData = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const [linked, available] = await Promise.all([
        testModulesService.getQuestionLessons(courseId, moduleId, questionId),
        coursesService.getCourseLessons(courseId),
      ]);
      setLinkedLessons(linked.lessons);
      setAvailableLessons(available);
    } catch {
      setError('Ошибка загрузки данных');
    } finally {
      setIsLoading(false);
    }
  };

  const handleToggleLesson = async (lessonId: string) => {
    const isLinked = linkedLessons.some((l) => l.lessonId === lessonId);
    const newLessonIds = isLinked
      ? linkedLessons.filter((l) => l.lessonId !== lessonId).map((l) => l.lessonId)
      : [...linkedLessons.map((l) => l.lessonId), lessonId];

    setIsSaving(true);
    setError(null);
    try {
      const result = await testModulesService.updateQuestionLessons(
        courseId,
        moduleId,
        questionId,
        newLessonIds
      );
      setLinkedLessons(result.lessons);
    } catch {
      setError('Ошибка сохранения');
    } finally {
      setIsSaving(false);
    }
  };

  const linkedLessonIds = new Set(linkedLessons.map((l) => l.lessonId));

  return (
    <div className="mt-3 border border-gray-200 rounded-xl overflow-hidden">
      <button
        onClick={() => setIsOpen(!isOpen)}
        className="w-full px-4 py-3 bg-gray-50 hover:bg-gray-100 flex items-center justify-between transition-colors"
      >
        <div className="flex items-center gap-2">
          <IconLink className="w-4 h-4 text-emerald-600" />
          <span className="text-sm font-medium text-gray-700">
            Связанные уроки ({linkedLessons.length})
          </span>
        </div>
        {isOpen ? (
          <IconChevronDown className="w-4 h-4 text-gray-400" />
        ) : (
          <IconChevronRight className="w-4 h-4 text-gray-400" />
        )}
      </button>

      {isOpen && (
        <div className="p-4 bg-white border-t border-gray-200">
          {error && (
            <div className="mb-3 p-2 bg-red-50 border border-red-200 rounded-lg text-sm text-red-600">
              {error}
            </div>
          )}

          {isLoading ? (
            <div className="text-center py-4">
              <div className="inline-block animate-spin rounded-full h-6 w-6 border-b-2 border-emerald-600"></div>
            </div>
          ) : (
            <>
              {linkedLessons.length > 0 && (
                <div className="mb-4">
                  <h5 className="text-xs font-medium text-gray-500 uppercase tracking-wide mb-2">
                    Привязанные уроки
                  </h5>
                  <div className="space-y-2">
                    {linkedLessons.map((lesson) => (
                      <div
                        key={lesson.lessonId}
                        className="p-3 bg-emerald-50 border border-emerald-200 rounded-lg"
                      >
                        <div className="flex items-start justify-between gap-2">
                          <div className="flex items-start gap-2 flex-1 min-w-0">
                            <IconBook className="w-4 h-4 text-emerald-600 mt-0.5 flex-shrink-0" />
                            <div className="min-w-0">
                              <p className="font-medium text-emerald-900">{lesson.lessonName}</p>
                              <p className="text-xs text-emerald-700 mt-1 line-clamp-2">
                                {lesson.textPreview}
                              </p>
                            </div>
                          </div>
                          <button
                            onClick={() => handleToggleLesson(lesson.lessonId)}
                            disabled={isSaving}
                            className="p-1 text-red-500 hover:bg-red-100 rounded transition-colors flex-shrink-0"
                            title="Отвязать урок"
                          >
                            <IconTrash className="w-4 h-4" />
                          </button>
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              )}

              {availableLessons.length > 0 && (
                <div>
                  <h5 className="text-xs font-medium text-gray-500 uppercase tracking-wide mb-2">
                    Доступные уроки курса
                  </h5>
                  <div className="space-y-2 max-h-64 overflow-y-auto">
                    {availableLessons
                      .filter((lesson) => !linkedLessonIds.has(lesson.id))
                      .map((lesson) => (
                        <button
                          key={lesson.id}
                          onClick={() => handleToggleLesson(lesson.id)}
                          disabled={isSaving}
                          className="w-full p-3 text-left bg-gray-50 hover:bg-gray-100 border border-gray-200 rounded-lg transition-colors"
                        >
                          <div className="flex items-start gap-2">
                            <IconBook className="w-4 h-4 text-gray-400 mt-0.5 flex-shrink-0" />
                            <div className="min-w-0 flex-1">
                              <p className="font-medium text-gray-900">{lesson.name}</p>
                              <p className="text-xs text-gray-500 mt-1 line-clamp-2">
                                {lesson.text?.slice(0, 200)}
                                {(lesson.text?.length || 0) > 200 ? '...' : ''}
                              </p>
                            </div>
                            <IconPlus className="w-4 h-4 text-gray-400 flex-shrink-0" />
                          </div>
                        </button>
                      ))}
                  </div>
                </div>
              )}

              {linkedLessons.length === 0 && availableLessons.length === 0 && (
                <p className="text-sm text-gray-500 text-center py-4">
                  В этом курсе пока нет уроков для привязки
                </p>
              )}

              {linkedLessons.length === 0 && availableLessons.length > 0 && (
                <p className="text-sm text-amber-600 text-center py-2 mt-2">
                  Привяжите уроки к вопросу для улучшения генерации вопросов проверки знаний
                </p>
              )}
            </>
          )}
        </div>
      )}
    </div>
  );
};
