import { useParams } from 'react-router-dom';
import { useEffect, useState, useMemo } from 'react';
import { coursesService } from '../../../shared/api/services';
import { enrollmentsService, type QuestionAttemptInfo } from '../../../shared/api/enrollments.service';
import { useEnrollmentsStore } from '../../store/enrollments.store';
import { useAuthStore } from '../../store/auth.store';
import { LoadingPage } from '../../../shared/ui/LoadingSpinner';
import { ErrorDisplay, NotFoundDisplay } from '../../../shared/ui/ErrorDisplay';
import { routes } from '../../../shared/types/routes';
import type { Course, CourseWithModulesDto, LessonProgressResponse, LessonDetailDto } from '../../../shared/types';
import { Link } from 'react-router-dom';
import { IconArrowLeft, IconBook, IconLayoutDashboard, IconCircle, IconCircleCheck, IconClipboardCheck, IconPlayerPlay } from '@tabler/icons-react';

type CourseData = Course | CourseWithModulesDto;

export function CourseDetailPage() {
  const { id } = useParams<{ id: string }>();
  const courseId = id ?? '';
  const [course, setCourse] = useState<CourseData | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [expandedModules, setExpandedModules] = useState<Set<string>>(new Set());
  const [questionAttempts, setQuestionAttempts] = useState<QuestionAttemptInfo[]>([]);
  const [lessonProgressData, setLessonProgressData] = useState<LessonProgressResponse[]>([]);

  const { user } = useAuthStore();
  const {
    currentEnrollment,
    enroll,
    unenroll,
    fetchEnrollmentStatus,
    markLessonCompleted,
    isLoading: enrollmentLoading
  } = useEnrollmentsStore();

  const isEnrolled = !!currentEnrollment;
  const isAuthor = course && 'authorId' in course ? course.authorId === user?.id : false;

  const isCourseWithModules = (c: CourseData): c is CourseWithModulesDto => {
    return 'learningModules' in c || 'testModules' in c;
  };

  useEffect(() => {
    if (!id) return;

    const fetchData = async () => {
      setLoading(true);
      try {
        let courseData: CourseData;

        if (user) {
          courseData = await coursesService.getCourseByIdWithLessons(id);
          await fetchEnrollmentStatus(id);
          try {
            const progress = await enrollmentsService.getCourseProgress(id);
            setLessonProgressData(progress);
            const attempts = await enrollmentsService.getQuestionAttempts(id);
            setQuestionAttempts(attempts);
          } catch {
            // Not enrolled - no progress
          }
        } else {
          courseData = await coursesService.getCourseById(id);
        }

        setCourse(courseData);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Ошибка загрузки');
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, [id, user]);

  const handleEnroll = async () => {
    if (!id) return;
    try {
      await enroll(id);
      const progress = await enrollmentsService.getCourseProgress(id);
      setLessonProgressData(progress);
      const attempts = await enrollmentsService.getQuestionAttempts(id);
      setQuestionAttempts(attempts);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Ошибка записи');
    }
  };

  const handleUnenroll = async () => {
    if (!id) return;
    try {
      await unenroll(id);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Ошибка отписки');
    }
  };

  const handleMarkLessonCompleted = async (lessonId: string) => {
    if (!id) return;
    try {
      await markLessonCompleted(id, lessonId);
      setLessonProgressData(prev => [...prev.filter(p => p.lessonId !== lessonId), { id: crypto.randomUUID(), lessonId, isCompleted: true, completedAt: new Date().toISOString() }]);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Ошибка отметки');
    }
  };

  const toggleModule = (moduleId: string) => {
    setExpandedModules((prev) => {
      const next = new Set(prev);
      if (next.has(moduleId)) {
        next.delete(moduleId);
      } else {
        next.add(moduleId);
      }
      return next;
    });
  };

  const isLessonCompleted = (lessonId: string) => {
    return lessonProgressData.some((p) => p.lessonId === lessonId && p.isCompleted);
  };

  const getCompletedLessonsCount = () => lessonProgressData.filter((p) => p.isCompleted).length;

  const getTotalLessonsCount = () => {
    if (!course || !isCourseWithModules(course)) return 0;
    return course.learningModules.reduce((sum, m) => sum + (m.lessons?.length || 0), 0);
  };

  const testModuleProgress = useMemo(() => {
    if (!course || !isCourseWithModules(course) || !course.testModules) return [];
    
    return course.testModules.map(module => {
      const moduleQuestions = module.questions || [];
      const totalQuestions = moduleQuestions.length;
      
      let correctCount = 0;
      let incorrectCount = 0;
      let pendingCount = 0;
      
      for (const question of moduleQuestions) {
        const attempt = questionAttempts.find(a => a.questionId === question.id);
        if (attempt) {
          if (attempt.isCorrect) {
            correctCount++;
          } else {
            incorrectCount++;
          }
        } else {
          pendingCount++;
        }
      }
      
      return {
        moduleId: module.id,
        moduleName: module.name,
        totalQuestions,
        correctCount,
        incorrectCount,
        pendingCount,
      };
    });
  }, [course, questionAttempts]);

  if (loading) {
    return <LoadingPage />;
  }

  if (error) {
    return <ErrorDisplay title="Ошибка загрузки" message={error} />;
  }

  if (!course) {
    return <NotFoundDisplay title="Курс не найден" message="Запрошенный курс не существует" />;
  }

  const courseName = course.name;
  const courseDescription = course.description;
  const isPublished = course.isPublished;
  const modulesCount = isCourseWithModules(course)
    ? course.learningModules.length + course.testModules.length
    : (course.modules?.length || 0);
  const totalLessons = getTotalLessonsCount();
  const completedLessons = getCompletedLessonsCount();

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200 sticky top-0 z-10">
        <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-4">
            <Link
              to="/"
              className="inline-flex items-center gap-2 text-blue-600 hover:text-blue-700 font-medium
                       transition-colors px-4 py-2 rounded-lg hover:bg-blue-50"
            >
              <IconArrowLeft className="w-5 h-5" />
              Назад к каталогу
            </Link>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Course Header Card */}
        <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden mb-8">
          {/* Gradient Banner */}
          <div className="h-32 bg-gradient-to-r from-blue-500 via-indigo-500 to-purple-500 relative">
            <div className="absolute inset-0 bg-black/10"></div>
            <div className="absolute -top-4 -right-4 w-32 h-32 bg-white/10 rounded-full"></div>
            <div className="absolute -bottom-8 -left-8 w-40 h-40 bg-white/10 rounded-full"></div>
          </div>

          <div className="p-8 -mt-16 relative">
            <div className="flex items-start justify-between">
              <div>
                <h1 className="text-3xl font-bold text-gray-900 mb-3">
                  {courseName}
                </h1>
                <div className="flex items-center gap-4 text-sm text-gray-500">
                  <span className="inline-flex items-center gap-1.5 px-3 py-1 bg-blue-100 text-blue-700 rounded-full font-medium">
                    <IconBook className="w-4 h-4" />
                    {modulesCount} {modulesCount === 1 ? 'модуль' : modulesCount >= 2 && modulesCount <= 4 ? 'модуля' : 'модулей'}
                  </span>
                </div>
              </div>
              <div className="flex flex-col gap-2">
                {user && !isAuthor && (
                  <>
                    {isEnrolled ? (
                      <button
                        onClick={handleUnenroll}
                        disabled={enrollmentLoading}
                        className="px-6 py-2.5 bg-red-100 text-red-700 font-medium rounded-xl hover:bg-red-200
                                 transition-colors disabled:opacity-50"
                      >
                        Отписаться
                      </button>
                    ) : isPublished ? (
                      <button
                        onClick={handleEnroll}
                        disabled={enrollmentLoading}
                        className="px-6 py-2.5 bg-gradient-to-r from-blue-600 to-indigo-600 text-white font-medium rounded-xl
                                 hover:from-blue-700 hover:to-indigo-700 transition-all shadow-lg disabled:opacity-50"
                      >
                        {enrollmentLoading ? 'Запись...' : 'Записаться на курс'}
                      </button>
                    ) : null}
                  </>
                )}
              </div>
            </div>

            {/* Progress Bar (if enrolled) */}
            {isEnrolled && totalLessons > 0 && (
              <div className="mt-6 p-4 bg-gradient-to-r from-green-50 to-emerald-50 rounded-xl border border-green-100">
                <div className="flex items-center justify-between mb-2">
                  <span className="text-sm font-medium text-gray-700">Ваш прогресс</span>
                  <span className="text-sm font-bold text-green-700">
                    {completedLessons} / {totalLessons} уроков
                  </span>
                </div>
                <div className="w-full bg-gray-200 rounded-full h-2.5">
                  <div
                    className="bg-gradient-to-r from-green-500 to-emerald-500 h-2.5 rounded-full transition-all duration-500"
                    style={{ width: `${(completedLessons / totalLessons) * 100}%` }}
                  ></div>
                </div>
              </div>
            )}
          </div>
        </div>

        {/* Description */}
        <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-8 mb-8">
          <h2 className="text-xl font-bold text-gray-900 mb-4 flex items-center gap-2">
            <span className="w-8 h-8 bg-blue-100 rounded-lg flex items-center justify-center">
              <svg className="w-4 h-4 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
              </svg>
            </span>
            Описание курса
          </h2>
          <p className="text-gray-600 leading-relaxed">
            {courseDescription}
          </p>
        </div>

        {/* Modules */}
        <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-8">
          <h3 className="text-xl font-bold text-gray-900 mb-6 flex items-center gap-2">
            <span className="w-8 h-8 bg-indigo-100 rounded-lg flex items-center justify-center">
              <IconLayoutDashboard className="w-4 h-4 text-indigo-600" />
            </span>
            Модули курса
          </h3>

          {modulesCount === 0 ? (
            <div className="text-center py-12">
              <div className="inline-flex items-center justify-center w-16 h-16 bg-gray-100 rounded-full mb-4">
                <IconLayoutDashboard className="w-8 h-8 text-gray-400" />
              </div>
              <p className="text-gray-600 font-medium mb-1">Модулей пока нет</p>
              <p className="text-gray-500 text-sm">Контент курса находится в разработке</p>
            </div>
          ) : isCourseWithModules(course) ? (
            <div className="space-y-3">
              {/* Learning Modules */}
              {course.learningModules.map((module) => {
                const isExpanded = expandedModules.has(module.id);
                const lessonsCount = module.lessons?.length || 0;

                return (
                  <div
                    key={module.id}
                    className="group p-5 bg-gradient-to-r from-gray-50 to-white rounded-xl border border-gray-100 hover:border-blue-200 hover:shadow-md transition-all duration-200"
                  >
                    <div
                      className="flex items-center gap-4 cursor-pointer"
                      onClick={() => toggleModule(module.id)}
                    >
                      <div className="flex-shrink-0 w-10 h-10 bg-gradient-to-br from-blue-500 to-indigo-500 rounded-lg flex items-center justify-center text-white font-bold text-sm">
                        {module.moduleOrderNumber}
                      </div>
                      <div className="flex-1">
                        <div className="flex items-center gap-2">
                          <h4 className="font-semibold text-gray-900 group-hover:text-blue-600 transition-colors">
                            {module.name}
                          </h4>
                          <span className="inline-flex items-center gap-1 px-2 py-0.5 bg-green-100 text-green-700 text-xs rounded-full">
                            <IconBook className="w-3 h-3" />
                            Учебный
                          </span>
                        </div>
                        <p className="text-sm text-gray-500">
                          {module.isActive ? 'Активен' : 'Неактивен'} • {lessonsCount} уроков
                        </p>
                      </div>
                      <IconArrowLeft className={`w-5 h-5 text-gray-300 group-hover:text-blue-500 transition-all ${isExpanded ? 'rotate-90' : ''}`} />
                    </div>

                    {isExpanded && (
                      <div className="mt-4 pt-4 border-t border-gray-100">
                        {isEnrolled && lessonsCount > 0 ? (
                          <>
                            <div className="space-y-2 mb-4">
                              {module.lessons.map((lesson: LessonDetailDto) => {
                                const completed = isLessonCompleted(lesson.id);
                                return (
                                  <div
                                    key={lesson.id}
                                    className="flex items-center justify-between p-3 bg-white rounded-lg border border-gray-100 hover:border-green-200 transition-colors"
                                  >
                                    <div className="flex items-center gap-3">
                                      {completed ? (
                                        <IconCircleCheck className="w-5 h-5 text-green-500" />
                                      ) : (
                                        <IconCircle className="w-5 h-5 text-gray-300" />
                                      )}
                                      <span className={`text-sm ${completed ? 'text-gray-900' : 'text-gray-600'}`}>
                                        {lesson.name}
                                      </span>
                                    </div>
                                    {!completed && (
                                      <button
                                        onClick={() => handleMarkLessonCompleted(lesson.id)}
                                        disabled={enrollmentLoading}
                                        className="text-xs px-3 py-1 bg-green-100 text-green-700 rounded-lg hover:bg-green-200 transition-colors disabled:opacity-50"
                                      >
                                        Отметить
                                      </button>
                                    )}
                                  </div>
                                );
                              })}
                            </div>
                            <Link
                              to={routes.learningModule(courseId, module.id)}
                              className="inline-flex items-center gap-2 w-full justify-center px-4 py-2 bg-blue-600 text-white font-medium rounded-lg hover:bg-blue-700 transition-colors"
                            >
                              <IconPlayerPlay className="w-4 h-4" />
                              Открыть модуль
                            </Link>
                          </>
                        ) : lessonsCount === 0 ? (
                          <p className="text-sm text-gray-500 italic">Уроки пока не добавлены</p>
                        ) : (
                          <p className="text-sm text-gray-500 italic">Запишитесь на курс, чтобы видеть содержимое модулей</p>
                        )}
                      </div>
                    )}
                  </div>
                );
              })}

              {/* Test Modules */}
              {course.testModules.map((module) => {
                const isExpanded = expandedModules.has(module.id);
                const questionsCount = module.questions?.length || 0;

                return (
                  <div
                    key={module.id}
                    className="group p-5 bg-gradient-to-r from-gray-50 to-white rounded-xl border border-gray-100 hover:border-blue-200 hover:shadow-md transition-all duration-200"
                  >
                    <div
                      className="flex items-center gap-4 cursor-pointer"
                      onClick={() => toggleModule(module.id)}
                    >
                      <div className="flex-shrink-0 w-10 h-10 bg-gradient-to-br from-purple-500 to-pink-500 rounded-lg flex items-center justify-center text-white font-bold text-sm">
                        {module.moduleOrderNumber}
                      </div>
                      <div className="flex-1">
                        <div className="flex items-center gap-2">
                          <h4 className="font-semibold text-gray-900 group-hover:text-blue-600 transition-colors">
                            {module.name}
                          </h4>
                          <span className="inline-flex items-center gap-1 px-2 py-0.5 bg-purple-100 text-purple-700 text-xs rounded-full">
                            <IconClipboardCheck className="w-3 h-3" />
                            Тест
                          </span>
                        </div>
                        <p className="text-sm text-gray-500">
                          {module.isActive ? 'Активен' : 'Неактивен'} • {questionsCount} вопросов • {module.maxAttempts} попыток
                        </p>
                        {isEnrolled && testModuleProgress.length > 0 && (() => {
                          const progress = testModuleProgress.find(p => p.moduleId === module.id);
                          if (!progress || progress.totalQuestions === 0) return null;
                          return (
                            <div className="mt-2 flex items-center gap-3 text-xs">
                              <span className="text-green-600 font-medium">{progress.correctCount} верно</span>
                              {progress.incorrectCount > 0 && (
                                <span className="text-red-500">{progress.incorrectCount} неверно</span>
                              )}
                              {progress.pendingCount > 0 && (
                                <span className="text-gray-400">{progress.pendingCount} без ответа</span>
                              )}
                              <span className="text-gray-300">•</span>
                              <span className="text-gray-600">
                                {progress.correctCount}/{progress.totalQuestions} вопросов
                              </span>
                            </div>
                          );
                        })()}
                      </div>
                      <IconArrowLeft className={`w-5 h-5 text-gray-300 group-hover:text-blue-500 transition-all ${isExpanded ? 'rotate-90' : ''}`} />
                    </div>

                    {isExpanded && (
                      <div className="mt-4 pt-4 border-t border-gray-100">
                        {questionsCount > 0 ? (
                          <>
                            <div className="space-y-2 mb-4">
                              {module.questions.map((question, index) => (
                                <div key={question.id} className="p-3 bg-white rounded-lg border border-gray-100">
                                  <span className="text-sm text-gray-600">
                                    {index + 1}. {question.questionText}
                                  </span>
                                </div>
                              ))}
                            </div>
                            {isEnrolled && (
                              <Link
                                to={routes.testModule(courseId, module.id)}
                                className="inline-flex items-center gap-2 w-full justify-center px-4 py-2 bg-purple-600 text-white font-medium rounded-lg hover:bg-purple-700 transition-colors"
                              >
                                <IconPlayerPlay className="w-4 h-4" />
                                Пройти тест
                              </Link>
                            )}
                          </>
                        ) : (
                          <p className="text-sm text-gray-500 italic">Вопросы пока не добавлены</p>
                        )}
                      </div>
                    )}
                  </div>
                );
              })}
            </div>
          ) : (
            /* Basic modules for anonymous/not enrolled users */
            <div className="space-y-3">
              {(course).modules?.map((module) => {
                const isExpanded = expandedModules.has(module.id);
                const hasLessons = 'lessons' in module && Array.isArray((module as { lessons?: unknown }).lessons);
                const hasQuestions = 'questions' in module && Array.isArray((module as { questions?: unknown }).questions);
                const isLearning = hasLessons;
                const isTest = hasQuestions;
                const lessonsOrQuestionsCount = isLearning
                  ? (module as { lessons: unknown[] }).lessons?.length || 0
                  : isTest ? (module as { questions: unknown[] }).questions?.length || 0 : 0;

                return (
                  <div
                    key={module.id}
                    className="group p-5 bg-gradient-to-r from-gray-50 to-white rounded-xl border border-gray-100 hover:border-blue-200 hover:shadow-md transition-all duration-200"
                  >
                    <div
                      className="flex items-center gap-4 cursor-pointer"
                      onClick={() => toggleModule(module.id)}
                    >
                      <div className={`flex-shrink-0 w-10 h-10 rounded-lg flex items-center justify-center text-white font-bold text-sm ${
                        isLearning ? 'bg-gradient-to-br from-blue-500 to-indigo-500' :
                        isTest ? 'bg-gradient-to-br from-purple-500 to-pink-500' :
                        'bg-gradient-to-br from-gray-500 to-slate-500'
                      }`}>
                        {module.moduleOrderNumber}
                      </div>
                      <div className="flex-1">
                        <div className="flex items-center gap-2">
                          <h4 className="font-semibold text-gray-900 group-hover:text-blue-600 transition-colors">
                            {module.name}
                          </h4>
                          {isLearning && (
                            <span className="inline-flex items-center gap-1 px-2 py-0.5 bg-green-100 text-green-700 text-xs rounded-full">
                              <IconBook className="w-3 h-3" />
                              Учебный
                            </span>
                          )}
                          {isTest && (
                            <span className="inline-flex items-center gap-1 px-2 py-0.5 bg-purple-100 text-purple-700 text-xs rounded-full">
                              <IconClipboardCheck className="w-3 h-3" />
                              Тест
                            </span>
                          )}
                        </div>
                        <p className="text-sm text-gray-500">
                          {module.isActive ? 'Активен' : 'Неактивен'}
                          {lessonsOrQuestionsCount > 0 && (
                            isLearning ? ` • ${lessonsOrQuestionsCount} уроков` : ` • ${lessonsOrQuestionsCount} вопросов`
                          )}
                        </p>
                      </div>
                      <IconArrowLeft className={`w-5 h-5 text-gray-300 group-hover:text-blue-500 transition-all ${isExpanded ? 'rotate-90' : ''}`} />
                    </div>
                  </div>
                );
              })}
            </div>
          )}
        </div>
      </main>
    </div>
  );
}
