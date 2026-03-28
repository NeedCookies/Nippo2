import { useParams, Link } from 'react-router-dom';
import { useEffect, useState } from 'react';
import { coursesService } from '../../../shared/api/services';
import { useEnrollmentsStore } from '../../store/enrollments.store';
import { LoadingPage } from '../../../shared/ui/LoadingSpinner';
import { ErrorDisplay, NotFoundDisplay } from '../../../shared/ui/ErrorDisplay';
import type { CourseWithModulesDto } from '../../../shared/types';
import { IconArrowLeft, IconChevronLeft, IconChevronRight, IconClipboardCheck } from '@tabler/icons-react';

export function TestModulePage() {
  const { courseId, moduleId } = useParams<{ courseId: string; moduleId: string }>();
  const [course, setCourse] = useState<CourseWithModulesDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [currentQuestionIndex, setCurrentQuestionIndex] = useState(0);
  const [answers, setAnswers] = useState<Record<string, string>>({});

  const { fetchEnrollmentStatus, currentEnrollment } = useEnrollmentsStore();
  const isEnrolled = !!currentEnrollment;

  useEffect(() => {
    if (!courseId) return;

    const fetchData = async () => {
      setLoading(true);
      try {
        await fetchEnrollmentStatus(courseId);
        const courseData = await coursesService.getCourseByIdWithLessons(courseId);
        setCourse(courseData);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Ошибка загрузки');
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
    return <NotFoundDisplay title="Доступ запрещен" message="Вы не записаны на этот курс" />;
  }

  const testModule = course.testModules?.find(m => m.id === moduleId);

  if (!testModule) {
    return <NotFoundDisplay title="Модуль не найден" message="Тестовый модуль не найден в этом курсе" />;
  }

  const questions = testModule.questions?.sort((a, b) => a.orderNumber - b.orderNumber) || [];
  const currentQuestion = questions[currentQuestionIndex];

  if (!currentQuestion) {
    return <NotFoundDisplay title="Вопросы не найдены" message="В этом тесте пока нет вопросов" />;
  }

  const hasPrev = currentQuestionIndex > 0;
  const hasNext = currentQuestionIndex < questions.length - 1;

  const goToPrev = () => {
    if (hasPrev) setCurrentQuestionIndex(i => i - 1);
  };

  const goToNext = () => {
    if (hasNext) setCurrentQuestionIndex(i => i + 1);
  };

  const handleAnswerChange = (questionId: string, answer: string) => {
    setAnswers(prev => ({ ...prev, [questionId]: answer }));
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200 sticky top-0 z-10">
        <div className="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-4 flex items-center justify-between">
            <Link
              to={`/courses/${courseId}`}
              className="inline-flex items-center gap-2 text-blue-600 hover:text-blue-700 font-medium transition-colors"
            >
              <IconArrowLeft className="w-5 h-5" />
              Назад к курсу
            </Link>
            <div className="text-sm text-gray-500">
              Вопрос {currentQuestionIndex + 1} из {questions.length}
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Module & Test Info */}
        <div className="mb-8">
          <div className="flex items-center gap-3 mb-2">
            <div className="w-10 h-10 bg-gradient-to-br from-purple-500 to-pink-500 rounded-lg flex items-center justify-center">
              <IconClipboardCheck className="w-5 h-5 text-white" />
            </div>
            <div>
              <h2 className="text-lg font-medium text-gray-500">{testModule.name}</h2>
              <p className="text-sm text-gray-400">Тест • {testModule.maxAttempts} попыток</p>
            </div>
          </div>
          <h1 className="text-2xl font-bold text-gray-900 mt-4">
            Вопрос {currentQuestionIndex + 1}
          </h1>
        </div>

        {/* Question Card */}
        <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden">
          <div className="p-8">
            <p className="text-lg text-gray-700 leading-relaxed">
              {currentQuestion.questionText}
            </p>
          </div>

          {/* Answer Input */}
          <div className="p-8 border-t border-gray-100 bg-gray-50">
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Ваш ответ
            </label>
            <textarea
              value={answers[currentQuestion.id] || ''}
              onChange={(e) => handleAnswerChange(currentQuestion.id, e.target.value)}
              placeholder="Введите ваш ответ..."
              className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 transition-colors resize-none"
              rows={4}
            />
          </div>

          {/* Navigation */}
          <div className="p-6 border-t border-gray-100">
            <div className="flex items-center justify-between">
              <button
                onClick={goToPrev}
                disabled={!hasPrev}
                className={`inline-flex items-center gap-2 px-4 py-2 rounded-lg font-medium transition-colors ${
                  hasPrev
                    ? 'bg-white text-gray-700 hover:bg-gray-100 shadow-sm border border-gray-200'
                    : 'text-gray-300 cursor-not-allowed'
                }`}
              >
                <IconChevronLeft className="w-5 h-5" />
                Предыдущий
              </button>

              {/* Questions Progress */}
              <div className="hidden md:flex items-center gap-2">
                {questions.map((question, index) => (
                  <button
                    key={question.id}
                    onClick={() => setCurrentQuestionIndex(index)}
                    className={`w-3 h-3 rounded-full transition-colors ${
                      index === currentQuestionIndex
                        ? 'bg-purple-600'
                        : answers[question.id]
                        ? 'bg-green-500'
                        : 'bg-gray-300 hover:bg-gray-400'
                    }`}
                    title={`Вопрос ${index + 1}`}
                  />
                ))}
              </div>

              <button
                onClick={goToNext}
                disabled={!hasNext}
                className={`inline-flex items-center gap-2 px-4 py-2 rounded-lg font-medium transition-colors ${
                  hasNext
                    ? 'bg-purple-600 text-white hover:bg-purple-700 shadow-sm'
                    : 'bg-gray-200 text-gray-400 cursor-not-allowed'
                }`}
              >
                Следующий
                <IconChevronRight className="w-5 h-5" />
              </button>
            </div>
          </div>
        </div>

        {/* Questions List */}
        <div className="mt-8 bg-white rounded-2xl shadow-sm border border-gray-100 p-6">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Все вопросы</h3>
          <div className="space-y-2">
            {questions.map((question, index) => (
              <button
                key={question.id}
                onClick={() => setCurrentQuestionIndex(index)}
                className={`w-full text-left p-3 rounded-lg transition-colors ${
                  index === currentQuestionIndex
                    ? 'bg-purple-100 text-purple-900 border border-purple-200'
                    : answers[question.id]
                    ? 'bg-green-50 text-green-900 border border-green-200 hover:bg-green-100'
                    : 'bg-gray-50 text-gray-700 border border-gray-200 hover:bg-gray-100'
                }`}
              >
                <div className="flex items-center gap-3">
                  <span className="font-medium">{index + 1}.</span>
                  <span className="line-clamp-1">{question.questionText}</span>
                  {answers[question.id] && (
                    <span className="ml-auto text-green-600">
                      <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 13l4 4L19 7" />
                      </svg>
                    </span>
                  )}
                </div>
              </button>
            ))}
          </div>
        </div>
      </main>
    </div>
  );
}
