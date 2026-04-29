import { useState, useEffect } from "react";
import { useParams, Link, useNavigate } from "react-router-dom";
import { coursesService } from "../../../shared/api/services";
import {
  gradingService,
  type StudentAnswerDto,
  type AiGradeResponse,
} from "../../../shared/api/grading.service";
import {
  verificationSessionService,
  type CreateVerificationSessionRequest,
} from "../../../shared/api/verification-session.service";
import { LoadingPage } from "../../../shared/ui/LoadingSpinner";
import { ErrorDisplay, NotFoundDisplay } from "../../../shared/ui/ErrorDisplay";
import { Button } from "../../../shared/ui/Button";
import { VerificationSessionModal } from "./VerificationSessionModal";
import { routes } from "../../../shared/types/routes";
import {
  IconArrowLeft,
  IconClipboardCheck,
  IconUser,
  IconCheck,
  IconX,
  IconBrain,
} from "@tabler/icons-react";

const GRADE_LABELS: Record<number, string> = {
  2: "2 - Неудовлетворительно",
  3: "3 - Удовлетворительно",
  4: "4 - Хорошо",
  5: "5 - Отлично",
};

export function TestModuleGradingPage() {
  const { courseId, moduleId, questionId } = useParams<{
    courseId: string;
    moduleId: string;
    questionId?: string;
  }>();

  const navigate = useNavigate();

  const [course, setCourse] = useState<any>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [answers, setAnswers] = useState<StudentAnswerDto[]>([]);
  const [gradingInProgress, setGradingInProgress] = useState<string | null>(
    null,
  );
  const [selectedGrade, setSelectedGrade] = useState<number>(3);

  // Verification session state
  const [isSessionModalOpen, setIsSessionModalOpen] = useState(false);
  const [isCreatingSession, setIsCreatingSession] = useState(false);
  const [selectedAttemptId, setSelectedAttemptId] = useState<string | null>(
    null,
  );
  const [existingSessions, setExistingSessions] = useState<
    Record<string, string>
  >({});

  useEffect(() => {
    if (!courseId) return;

    const fetchData = async () => {
      setLoading(true);
      try {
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
  }, [courseId]);

  useEffect(() => {
    if (!courseId || !moduleId || !questionId) return;

    const fetchAnswers = async () => {
      try {
        const answersData = await gradingService.getStudentAnswers(
          courseId,
          moduleId,
          questionId,
        );
        setAnswers(answersData);

        // Проверяем существующие сессии для каждого ответа
        const sessions: Record<string, string> = {};
        for (const answer of answersData) {
          try {
            const session =
              await verificationSessionService.getSessionByAttemptId(
                answer.attemptId,
              );
            if (session && session.status !== "Cancelled") {
              sessions[answer.attemptId] = session.id;
            }
          } catch {
            // Нет сессии - это нормально
          }
        }
        setExistingSessions(sessions);
      } catch (err) {
        console.error("Failed to fetch answers:", err);
      }
    };

    fetchAnswers();
  }, [courseId, moduleId, questionId]);

  const handleGrade = async (attemptId: string) => {
    if (!courseId || !moduleId || !questionId) return;

    setGradingInProgress(attemptId);
    try {
      await gradingService.gradeAnswer(
        courseId,
        moduleId,
        questionId,
        attemptId,
        selectedGrade,
      );

      setAnswers((prev) =>
        prev.map((a) =>
          a.attemptId === attemptId
            ? {
                ...a,
                grade: selectedGrade,
                isGraded: true,
                gradedAt: new Date().toISOString(),
              }
            : a,
        ),
      );
    } catch (err) {
      console.error("Failed to grade answer:", err);
    } finally {
      setGradingInProgress(null);
    }
  };

  const [aiGradingInProgress, setAiGradingInProgress] = useState<string | null>(null);
  const [aiResults, setAiResults] = useState<Record<string, AiGradeResponse>>({});

  const handleAiGrade = async (attemptId: string) => {
    if (!courseId || !moduleId || !questionId) return;

    setAiGradingInProgress(attemptId);
    try {
      const result = await gradingService.gradeWithAi(
        courseId,
        moduleId,
        questionId,
        attemptId,
      );

      setAiResults((prev) => ({ ...prev, [attemptId]: result }));
      setAnswers((prev) =>
        prev.map((a) =>
          a.attemptId === attemptId
            ? {
                ...a,
                grade: result.grade,
                aiComment: result.aiComment,
                isGraded: true,
                gradedAt: new Date().toISOString(),
              }
            : a,
        ),
      );
    } catch (err) {
      console.error("Failed to AI grade answer:", err);
      alert(err instanceof Error ? err.message : "Ошибка AI-оценивания");
    } finally {
      setAiGradingInProgress(null);
    }
  };

  const handleOpenSessionModal = (attemptId: string) => {
    const existingSessionId = existingSessions[attemptId];

    if (existingSessionId) {
      // Переходим к существующей сессии
      navigate(
        routes.verificationSession(
          courseId!,
          moduleId!,
          questionId!,
          existingSessionId,
        ),
      );
      return;
    }

    // Открываем модалку создания новой сессии
    setSelectedAttemptId(attemptId);
    setIsSessionModalOpen(true);
  };

  const handleCreateSession = async (
    questionsCount: number,
    difficulty: string,
  ) => {
    if (!selectedAttemptId) return;

    setIsCreatingSession(true);
    try {
      const request: CreateVerificationSessionRequest = {
        attemptId: selectedAttemptId,
        questionsCount,
        difficulty: difficulty as "easy" | "medium" | "hard",
      };

      const session = await verificationSessionService.createSession(request);

      // Navigate to session page
      navigate(
        routes.verificationSession(
          courseId!,
          moduleId!,
          questionId!,
          session.id,
        ),
      );
    } catch (err) {
      console.error("Failed to create session:", err);
      throw err; // Re-throw to be caught by modal
    } finally {
      setIsCreatingSession(false);
    }
  };

  if (loading) {
    return <LoadingPage />;
  }

  if (error) {
    return <ErrorDisplay title="Ошибка загрузки" message={error} />;
  }

  if (!course) {
    return <NotFoundDisplay title="Курс не найден" />;
  }

  const testModule = course.testModules?.find((m: any) => m.id === moduleId);

  if (!testModule) {
    return <NotFoundDisplay title="Модуль не найден" />;
  }

  const openEndedQuestions =
    testModule.questions?.filter((q: any) => q.isOpenEnded) || [];

  const currentQuestion = questionId
    ? openEndedQuestions.find((q: any) => q.id === questionId)
    : null;

  const currentAnswers = currentQuestion
    ? answers.filter((a) => a.attemptId)
    : [];

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200 sticky top-0 z-10">
        <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-4 flex items-center justify-between">
            <Link
              to={routes.profileCourse(courseId!)}
              className="inline-flex items-center gap-2 text-blue-600 hover:text-blue-700 font-medium transition-colors"
            >
              <IconArrowLeft className="w-5 h-5" />
              Назад к редактированию курса
            </Link>
            <div className="text-sm text-gray-500">Проверка ответов</div>
          </div>
        </div>
      </header>

      <main className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Module Info */}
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
                Тест • Вопросы с открытым ответом
              </p>
            </div>
          </div>
          <h1 className="text-2xl font-bold text-gray-900 mt-4">
            Проверка ответов студентов
          </h1>
        </div>

        {/* Questions List */}
        <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden mb-8">
          <div className="p-6 border-b border-gray-100">
            <h3 className="text-lg font-semibold text-gray-900">
              Вопросы для проверки
            </h3>
          </div>
          <div className="divide-y divide-gray-100">
            {openEndedQuestions.length === 0 ? (
              <div className="p-6 text-center text-gray-500">
                Нет вопросов с открытым ответом
              </div>
            ) : (
              openEndedQuestions.map((question: any) => {
                const questionAnswers = answers.filter(
                  (a) => !a.isGraded,
                ).length;
                return (
                  <Link
                    key={question.id}
                    to={routes.testModuleGrading(
                      courseId!,
                      moduleId!,
                      question.id,
                    )}
                    className={`block p-4 hover:bg-gray-50 transition-colors ${
                      questionId === question.id ? "bg-purple-50" : ""
                    }`}
                  >
                    <div className="flex items-center justify-between">
                      <div className="flex-1 min-w-0">
                        <p className="text-sm font-medium text-gray-900 truncate">
                          {question.questionText}
                        </p>
                        <p className="text-xs text-gray-500 mt-1">
                          {questionAnswers} непроверенных ответов
                        </p>
                      </div>
                      <div className="ml-4">
                        <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-purple-100 text-purple-800">
                          Открытый вопрос
                        </span>
                      </div>
                    </div>
                  </Link>
                );
              })
            )}
          </div>
        </div>

        {/* Answers List for Selected Question */}
        {currentQuestion && (
          <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden">
            <div className="p-6 border-b border-gray-100">
              <h3 className="text-lg font-semibold text-gray-900">
                Ответы на вопрос
              </h3>
              <p className="text-sm text-gray-500 mt-1">
                {currentQuestion.questionText}
              </p>
            </div>

            {currentAnswers.length === 0 ? (
              <div className="p-6 text-center text-gray-500">
                Нет ответов на этот вопрос
              </div>
            ) : (
              <div className="divide-y divide-gray-100">
                {currentAnswers.map((answer) => (
                  <div key={answer.attemptId} className="p-6">
                    {/* Student Info */}
                    <div className="flex items-center gap-2 mb-3">
                      <IconUser className="w-5 h-5 text-gray-400" />
                      <span className="font-medium text-gray-900">
                        {answer.studentName}
                      </span>
                      <span className="text-gray-500 text-sm">
                        ({answer.studentEmail})
                      </span>
                    </div>

                    {/* Answer */}
                    <div className="mb-4">
                      <p className="text-sm font-medium text-gray-700 mb-1">
                        Ответ студента:
                      </p>
                      <div className="p-4 bg-gray-50 rounded-lg border border-gray-200">
                        <p className="text-gray-700 whitespace-pre-wrap">
                          {answer.answer}
                        </p>
                      </div>
                      <p className="text-xs text-gray-400 mt-1">
                        Отправлено:{" "}
                        {new Date(answer.submittedAt).toLocaleString("ru-RU")}
                      </p>
                    </div>

                    {/* Grade Display */}
                    {answer.isGraded ? (
                      <div
                        className={`p-4 rounded-lg border ${
                          (answer.grade ?? 0) >= 3
                            ? "bg-green-50 border-green-200"
                            : "bg-red-50 border-red-200"
                        }`}
                      >
                        <div className="flex items-center gap-2">
                          {(answer.grade ?? 0) >= 3 ? (
                            <IconCheck className="w-5 h-5 text-green-600" />
                          ) : (
                            <IconX className="w-5 h-5 text-red-600" />
                          )}
                          <span
                            className={`font-medium ${
                              (answer.grade ?? 0) >= 3
                                ? "text-green-700"
                                : "text-red-700"
                            }`}
                          >
                            Оценка: {answer.grade} -{" "}
                            {(answer.grade ?? 0) >= 3
                              ? "Зачтено"
                              : "Не зачтено"}
                          </span>
                          {answer.gradedAt && (
                            <span className="text-sm text-gray-500 ml-2">
                              (
                              {new Date(answer.gradedAt).toLocaleDateString(
                                "ru-RU",
                              )}
                              )
</span>
                          )}
                        </div>
                      </div>
                    ) : (
                      /* Grade Form */
                      <div className="space-y-4">
                        <div className="flex items-center gap-4">
                          <div className="flex gap-2">
                            {[2, 3, 4, 5].map((grade) => (
                              <button
                                key={grade}
                                onClick={() => setSelectedGrade(grade)}
                                className={`px-3 py-2 rounded-lg text-sm font-medium transition-colors ${
                                  selectedGrade === grade
                                    ? "bg-purple-600 text-white"
                                    : "bg-gray-100 text-gray-700 hover:bg-gray-200"
                                }`}
                              >
                                {grade}
                              </button>
                            ))}
                          </div>
                          <select
                            value={selectedGrade}
                            onChange={(e) =>
                              setSelectedGrade(Number(e.target.value))
                            }
                            className="px-3 py-2 border border-gray-300 rounded-lg text-sm"
                          >
                            {Object.entries(GRADE_LABELS).map(
                              ([value, label]) => (
                                <option key={value} value={value}>
                                  {label}
                                </option>
                              ),
                            )}
                          </select>
                          <Button
                            onClick={() => handleGrade(answer.attemptId)}
                            disabled={gradingInProgress === answer.attemptId}
                            variant="primary"
                            size="sm"
                          >
                            {gradingInProgress === answer.attemptId
                              ? "Сохранение..."
                              : "Выставить оценку"}
                          </Button>
                          <Button
                            onClick={() => handleAiGrade(answer.attemptId)}
                            disabled={aiGradingInProgress === answer.attemptId}
                            variant="secondary"
                            size="sm"
                            className="bg-gradient-to-r from-purple-600 to-pink-600 text-white border-none"
                          >
                            {aiGradingInProgress === answer.attemptId
                              ? "AI оценивает..."
                              : "Автоматическая оценка"}
                          </Button>
                        </div>

                        {/* AI Result Display */}
                        {aiResults[answer.attemptId] && (
                          <div className="mt-4 p-4 bg-purple-50 rounded-lg border border-purple-200">
                            <div className="flex items-center gap-2 mb-3">
                              <IconBrain className="w-5 h-5 text-purple-600" />
                              <span className="font-medium text-purple-900">
                                AI-оценка: {aiResults[answer.attemptId].grade}
                              </span>
                            </div>
                            <div className="space-y-2">
                              {aiResults[answer.attemptId].criteria.map(
                                (criterion, idx) => (
                                  <div
                                    key={idx}
                                    className="flex items-start gap-2 text-sm"
                                  >
                                    <span className="font-medium text-gray-700">
                                      {criterion.name}:
                                    </span>
                                    <span className="text-gray-600">
                                      {criterion.grade}/5
                                    </span>
                                    <span className="text-gray-500">
                                      - {criterion.comment}
                                    </span>
                                  </div>
                                ),
                              )}
                            </div>
                            {aiResults[answer.attemptId]
                              .overallComment && (
                              <p className="mt-3 text-sm text-purple-700 italic">
                                {aiResults[answer.attemptId].overallComment}
                              </p>
                            )}
                            <div className="mt-3 pt-3 border-t border-purple-200">
                              <Button
                                onClick={() =>
                                  handleAiGrade(answer.attemptId)
                                }
                                disabled={
                                  aiGradingInProgress === answer.attemptId
                                }
                                variant="outline"
                                size="sm"
                              >
                                Провести повторную оценку
                              </Button>
                            </div>
                          </div>
                        )}

                        {/* AI Verification Button */}
                        <div className="pt-4 border-t border-gray-200">
                          {existingSessions[answer.attemptId] ? (
                            <div className="flex items-center gap-3">
                              <Button
                                onClick={() =>
                                  handleOpenSessionModal(answer.attemptId)
                                }
                                variant="secondary"
                                size="sm"
                                className="bg-gradient-to-r from-emerald-600 to-green-600 text-white border-none hover:from-emerald-700 hover:to-green-700"
                              >
                                <IconBrain className="w-4 h-4 mr-2" />
                                Открыть сессию проверки
                              </Button>
                              <span className="text-xs text-emerald-600 font-medium">
                                Сессия уже создана
                              </span>
                            </div>
                          ) : (
                            <>
                              <Button
                                onClick={() =>
                                  handleOpenSessionModal(answer.attemptId)
                                }
                                variant="secondary"
                                size="sm"
                                className="bg-gradient-to-r from-violet-600 to-purple-600 text-white border-none hover:from-violet-700 hover:to-purple-700"
                              >
                                <IconBrain className="w-4 h-4 mr-2" />
                                ИИ-проверка знаний
                              </Button>
                              <p className="text-xs text-gray-500 mt-2">
                                ИИ сгенерирует персонализированные вопросы на
                                основе ответа студента
                              </p>
                            </>
                          )}
                        </div>
                      </div>
                    )}
                  </div>
                ))}
              </div>
            )}
          </div>
        )}
      </main>

      {/* Verification Session Modal */}
      <VerificationSessionModal
        isOpen={isSessionModalOpen}
        onClose={() => setIsSessionModalOpen(false)}
        onCreateSession={handleCreateSession}
        isCreating={isCreatingSession}
      />
    </div>
  );
}
