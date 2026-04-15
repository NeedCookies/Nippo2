import { useParams, Link } from "react-router-dom";
import { useEffect, useState } from "react";
import { coursesService } from "../../../shared/api/services";
import { useEnrollmentsStore } from "../../store/enrollments.store";
import { LoadingPage } from "../../../shared/ui/LoadingSpinner";
import { ErrorDisplay, NotFoundDisplay } from "../../../shared/ui/ErrorDisplay";
import { routes } from "../../../shared/types/routes";
import type { CourseWithModulesDto } from "../../../shared/types";
import {
  IconArrowLeft,
  IconChevronLeft,
  IconChevronRight,
} from "@tabler/icons-react";

export function LearningModulePage() {
  const { courseId, moduleId } = useParams<{
    courseId: string;
    moduleId: string;
  }>();
  const [course, setCourse] = useState<CourseWithModulesDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [currentLessonIndex, setCurrentLessonIndex] = useState(0);

  const { fetchEnrollmentStatus, currentEnrollment } = useEnrollmentsStore();
  const isEnrolled = !!currentEnrollment;

  useEffect(() => {
    if (!courseId) return;

    const fetchData = async () => {
      setLoading(true);
      try {
        await fetchEnrollmentStatus(courseId);
        const courseData =
          await coursesService.getCourseByIdWithLessons(courseId);
        setCourse(courseData);
      } catch (err) {
        setError(err instanceof Error ? err.message : "Ошибка загрузки");
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, [courseId, fetchEnrollmentStatus]);

  if (loading) {
    return <LoadingPage />;
  }

  if (error) {
    return <ErrorDisplay title="Ошибка загрузки" message={error} />;
  }

  if (!course) {
    return <NotFoundDisplay title="Курс не найден" />;
  }

  if (!isEnrolled) {
    return (
      <NotFoundDisplay
        title="Доступ запрещен"
        message="Вы не записаны на этот курс"
      />
    );
  }

  const learningModule = course.learningModules?.find((m) => m.id === moduleId);

  if (!learningModule) {
    return (
      <NotFoundDisplay
        title="Модуль не найден"
        message="Учебный модуль не найден в этом курсе"
      />
    );
  }

  const lessons =
    learningModule.lessons?.sort((a, b) => a.orderNumber - b.orderNumber) || [];
  const currentLesson = lessons[currentLessonIndex];

  if (!currentLesson) {
    return (
      <NotFoundDisplay
        title="Уроки не найдены"
        message="В этом модуле пока нет уроков"
      />
    );
  }

  const hasPrev = currentLessonIndex > 0;
  const hasNext = currentLessonIndex < lessons.length - 1;

  const goToPrev = () => {
    if (hasPrev) setCurrentLessonIndex((i) => i - 1);
  };

  const goToNext = () => {
    if (hasNext) setCurrentLessonIndex((i) => i + 1);
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200 sticky top-0 z-10">
        <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-4 flex items-center justify-between">
            <Link
              to={routes.courseDetail(courseId!)}
              className="inline-flex items-center gap-2 text-blue-600 hover:text-blue-700 font-medium transition-colors"
            >
              <IconArrowLeft className="w-5 h-5" />
              Назад к курсу
            </Link>
            <div className="text-sm text-gray-500">
              Урок {currentLessonIndex + 1} из {lessons.length}
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Module & Lesson Title */}
        <div className="mb-8">
          <h2 className="text-lg font-medium text-gray-500 mb-2">
            {learningModule.name}
          </h2>
          <h1 className="text-3xl font-bold text-gray-900">
            {currentLesson.name}
          </h1>
        </div>

        {/* Lesson Content */}
        <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden">
          {/* Text Content */}
          {currentLesson.text && (
            <div className="p-8 prose max-w-none">
              <div className="whitespace-pre-wrap text-gray-700 leading-relaxed">
                {currentLesson.text}
              </div>
            </div>
          )}

          {/* Images */}
          {currentLesson.imageUrls && currentLesson.imageUrls.length > 0 && (
            <div className="p-8 border-t border-gray-100">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">
                Изображения
              </h3>
              <div className="space-y-4">
                {currentLesson.imageUrls.map((url, index) => (
                  <img
                    key={index}
                    src={url}
                    alt={`Изображение ${index + 1}`}
                    className="w-full rounded-lg shadow-md"
                  />
                ))}
              </div>
            </div>
          )}

          {/* Videos */}
          {currentLesson.videoUrls && currentLesson.videoUrls.length > 0 && (
            <div className="p-8 border-t border-gray-100">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">
                Видео
              </h3>
              <div className="space-y-4">
                {currentLesson.videoUrls.map((url, index) => (
                  <div
                    key={index}
                    className="aspect-video bg-gray-100 rounded-lg flex items-center justify-center"
                  >
                    <video
                      src={url}
                      controls
                      className="w-full max-w-2xl rounded-lg shadow-md"
                    >
                      Ваш браузер не поддерживает видео.
                    </video>
                  </div>
                ))}
              </div>
            </div>
          )}

          {/* Navigation */}
          <div className="p-6 border-t border-gray-100 bg-gray-50">
            <div className="flex items-center justify-between">
              <button
                onClick={goToPrev}
                disabled={!hasPrev}
                className={`inline-flex items-center gap-2 px-4 py-2 rounded-lg font-medium transition-colors ${
                  hasPrev
                    ? "bg-white text-gray-700 hover:bg-gray-100 shadow-sm"
                    : "text-gray-300 cursor-not-allowed"
                }`}
              >
                <IconChevronLeft className="w-5 h-5" />
                Предыдущий урок
              </button>

              {/* Lesson List */}
              <div className="hidden md:flex items-center gap-2">
                {lessons.map((lesson, index) => (
                  <button
                    key={lesson.id}
                    onClick={() => setCurrentLessonIndex(index)}
                    className={`w-3 h-3 rounded-full transition-colors ${
                      index === currentLessonIndex
                        ? "bg-blue-600"
                        : index < currentLessonIndex
                          ? "bg-green-500"
                          : "bg-gray-300 hover:bg-gray-400"
                    }`}
                    title={lesson.name}
                  />
                ))}
              </div>

              <button
                onClick={goToNext}
                disabled={!hasNext}
                className={`inline-flex items-center gap-2 px-4 py-2 rounded-lg font-medium transition-colors ${
                  hasNext
                    ? "bg-blue-600 text-white hover:bg-blue-700 shadow-sm"
                    : "bg-gray-200 text-gray-400 cursor-not-allowed"
                }`}
              >
                Следующий урок
                <IconChevronRight className="w-5 h-5" />
              </button>
            </div>
          </div>
        </div>
      </main>
    </div>
  );
}
