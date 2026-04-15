import { useParams, Link } from "react-router-dom";
import { useEffect, useState, useMemo } from "react";
import { AxiosError } from "axios";
import { coursesService } from "../../../shared/api/services";
import { enrollmentsService } from "../../../shared/api/enrollments.service";
import { useEnrollmentsStore } from "../../store/enrollments.store";
import { LoadingPage } from "../../../shared/ui/LoadingSpinner";
import { ErrorDisplay, NotFoundDisplay } from "../../../shared/ui/ErrorDisplay";
import { routes } from "../../../shared/types/routes";
import { RegularQuestion, OpenEndedQuestion } from "./components";
import { IconArrowLeft, IconClipboardCheck } from "@tabler/icons-react";
import type { CourseWithModulesDto, QuestionDto } from "../../../shared/types";

interface AnswerResult {
  isCorrect: boolean;
  remainingAttempts: number;
  userAnswer: string;
  grade?: number;
  isGraded: boolean;
  gradedAt?: string;
}

export function TestModulePage() {
  const { courseId, moduleId } = useParams<{
    courseId: string;
    moduleId: string;
  }>();
  const [course, setCourse] = useState<CourseWithModulesDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [answers, setAnswers] = useState<Record<string, string>>({});
  const [answerResults, setAnswerResults] = useState<
    Record<string, AnswerResult>
  >({});
  const [submitting, setSubmitting] = useState(false);

  const { fetchEnrollmentStatus, currentEnrollment } = useEnrollmentsStore();
  const isEnrolled = !!currentEnrollment;

  const testModule = course?.testModules?.find((m) => m.id === moduleId);
  const questions =
    testModule?.questions?.sort((a, b) => a.orderNumber - b.orderNumber) || [];

  const regularQuestions = useMemo(
    () => questions.filter((q) => !q.isOpenEnded),
    [questions],
  );

  const openEndedQuestions = useMemo(
    () => questions.filter((q) => q.isOpenEnded),
    [questions],
  );

  useEffect(() => {
    if (!courseId) return;

    const fetchData = async () => {
      setLoading(true);
      try {
        await fetchEnrollmentStatus(courseId);
        const courseData =
          await coursesService.getCourseByIdWithLessons(courseId);
        setCourse(courseData);

        const attempts = await enrollmentsService.getQuestionAttempts(courseId);

        if (attempts.length > 0 && courseData.testModules) {
          const currentTestModule = courseData.testModules.find(
            (m) => m.id === moduleId,
          );
          const maxAttempts = currentTestModule?.maxAttempts || 3;

          const results: Record<string, AnswerResult> = {};
          const answersMap: Record<string, string> = {};

          for (const attempt of attempts) {
            const question = currentTestModule?.questions?.find(
              (q) => q.id === attempt.questionId,
            );
            if (!question) continue;

            let remaining: number;
            if (question.isOpenEnded) {
              remaining = attempt.attemptsCount > 0 ? 0 : 1;
            } else {
              remaining = Math.max(0, maxAttempts - attempt.attemptsCount);
            }
            results[attempt.questionId] = {
              isCorrect: attempt.isCorrect,
              remainingAttempts: remaining,
              userAnswer: attempt.lastAnswer,
              grade: attempt.grade,
              isGraded: attempt.isGraded,
              gradedAt: attempt.gradedAt,
            };
            answersMap[attempt.questionId] = attempt.lastAnswer;
          }

          setAnswerResults(results);
          setAnswers(answersMap);
        }
      } catch (err) {
        setError(err instanceof Error ? err.message : "Ошибка загрузки");
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, [courseId, moduleId, fetchEnrollmentStatus]);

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

  if (!testModule) {
    return (
      <NotFoundDisplay
        title="Модуль не найден"
        message="Тестовый модуль не найден в этом курсе"
      />
    );
  }

  const handleAnswerChange = (questionId: string, answer: string) => {
    setAnswers((prev) => ({ ...prev, [questionId]: answer }));
  };

  const handleSubmitAnswer = async (question: QuestionDto) => {
    if (!courseId) return;

    const answer = answers[question.id];
    if (!answer?.trim()) return;

    setSubmitting(true);
    try {
      const result = await enrollmentsService.submitAnswer(courseId, {
        questionId: question.id,
        answer: answer.trim(),
      });

      setAnswerResults((prev) => ({
        ...prev,
        [question.id]: {
          isCorrect: result.isCorrect,
          remainingAttempts: result.remainingAttempts,
          userAnswer: result.userAnswer,
          grade: undefined,
          isGraded: false,
        },
      }));

      if (result.isCorrect && !result.isOpenEnded) {
        setAnswers((prev) => ({ ...prev, [question.id]: "" }));
      }
    } catch (err: unknown) {
      const axiosError = err as AxiosError<{ message?: string }>;
      const responseData = axiosError.response?.data;
      if (typeof responseData === "string") {
        console.error("Error:", responseData);
      } else if (responseData?.message) {
        console.error("Error:", responseData.message);
      }
      setAnswerResults((prev) => ({
        ...prev,
        [question.id]: {
          isCorrect: false,
          remainingAttempts: 0,
          userAnswer: answers[question.id] || "",
          grade: undefined,
          isGraded: false,
        },
      }));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200 sticky top-0 z-10">
        <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-4 flex items-center justify-between">
            <Link
              to={routes.courseDetail(courseId!)}
              className="inline-flex items-center gap-2 text-blue-600 hover:text-blue-700 font-medium transition-colors"
            >
              <IconArrowLeft className="w-5 h-5" />
              Назад к курсу
            </Link>
            <div className="text-sm text-gray-500">
              {questions.length} вопросов
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Module & Test Info */}
        <div className="mb-8">
          <div className="flex items-center gap-3 mb-2">
            <div className="w-10 h-10 bg-gradient-to-br from-purple-500 to-pink-500 rounded-lg flex items-center justify-center">
              <IconClipboardCheck className="w-5 h-5 text-white" />
            </div>
            <div>
              <h2 className="text-lg font-medium text-gray-500">
                {testModule.name}
              </h2>
              <p className="text-sm text-gray-400">
                Тест • {testModule.maxAttempts} попыток на вопрос
              </p>
            </div>
          </div>
          <h1 className="text-2xl font-bold text-gray-900 mt-4">Тест</h1>
        </div>

        {/* Regular Questions Section */}
        {regularQuestions.length > 0 && (
          <div className="mb-8">
            <h2 className="text-xl font-semibold text-gray-900 mb-4">
              Обычные вопросы ({regularQuestions.length})
            </h2>
            <div className="space-y-6">
              {regularQuestions.map((question) => (
                <RegularQuestion
                  key={question.id}
                  question={question}
                  answer={answers[question.id] || ""}
                  result={answerResults[question.id]}
                  onAnswerChange={handleAnswerChange}
                  onSubmit={() => handleSubmitAnswer(question)}
                  submitting={submitting}
                />
              ))}
            </div>
          </div>
        )}

        {/* Open-Ended Questions Section */}
        {openEndedQuestions.length > 0 && (
          <div className="mb-8">
            <h2 className="text-xl font-semibold text-gray-900 mb-4">
              Открытые вопросы ({openEndedQuestions.length})
            </h2>
            <div className="space-y-6">
              {openEndedQuestions.map((question) => (
                <OpenEndedQuestion
                  key={question.id}
                  question={question}
                  answer={answers[question.id] || ""}
                  result={answerResults[question.id]}
                  onAnswerChange={handleAnswerChange}
                  onSubmit={() => handleSubmitAnswer(question)}
                  submitting={submitting}
                />
              ))}
            </div>
          </div>
        )}
      </main>
    </div>
  );
}
