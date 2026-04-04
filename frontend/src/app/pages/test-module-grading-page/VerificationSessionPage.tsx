import { useState, useEffect } from "react";
import { useParams, Link, useNavigate } from "react-router-dom";
import {
  verificationSessionService,
  type VerificationSessionDto,
  type GeneratedQuestionDto,
} from "../../../shared/api/verification-session.service";
import { VerificationSessionModal } from "./VerificationSessionModal";
import { LoadingPage } from "../../../shared/ui/LoadingSpinner";
import { ErrorDisplay } from "../../../shared/ui/ErrorDisplay";
import { Button } from "../../../shared/ui/Button";
import { routes } from "../../../shared/types/routes";
import {
  IconArrowLeft,
  IconBrain,
  IconClock,
  IconCheck,
  IconX,
  IconTrash,
  IconFileText,
  IconPlayerPlay,
  IconRefresh,
} from "@tabler/icons-react";

export function VerificationSessionPage() {
  const { courseId, moduleId, questionId, sessionId } = useParams<{
    courseId: string;
    moduleId: string;
    questionId: string;
    sessionId: string;
  }>();

  const navigate = useNavigate();
  const [session, setSession] = useState<VerificationSessionDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [actionInProgress, setActionInProgress] = useState<string | null>(null);
  const [isRegenerateModalOpen, setIsRegenerateModalOpen] = useState(false);
  const [isRegenerating, setIsRegenerating] = useState(false);

  useEffect(() => {
    if (!sessionId) return;

    const fetchSession = async () => {
      setLoading(true);
      try {
        const data = await verificationSessionService.getSession(sessionId);
        setSession(data);
      } catch (err) {
        setError(err instanceof Error ? err.message : "Ошибка загрузки сессии");
      } finally {
        setLoading(false);
      }
    };

    fetchSession();
  }, [sessionId]);

  const handleStart = async () => {
    if (!sessionId) return;

    setActionInProgress("start");
    try {
      const data = await verificationSessionService.startSession(sessionId);
      setSession(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Ошибка запуска сессии");
    } finally {
      setActionInProgress(null);
    }
  };

  const handleComplete = async () => {
    if (!sessionId) return;

    setActionInProgress("complete");
    try {
      const data = await verificationSessionService.completeSession(sessionId);
      setSession(data);
      // Можно перенаправить на страницу результатов
    } catch (err) {
      setError(err instanceof Error ? err.message : "Ошибка завершения сессии");
    } finally {
      setActionInProgress(null);
    }
  };

  const handleCancel = async () => {
    if (!sessionId || !confirm("Вы уверены, что хотите отменить сессию?"))
      return;

    setActionInProgress("cancel");
    try {
      await verificationSessionService.cancelSession(sessionId);
      navigate(routes.testModuleGrading(courseId!, moduleId!, questionId));
    } catch (err) {
      setError(err instanceof Error ? err.message : "Ошибка отмены сессии");
    } finally {
      setActionInProgress(null);
    }
  };

  const handleRegenerateQuestions = async (
    questionsCount: number,
    difficulty: string,
  ) => {
    if (!sessionId) return;

    setIsRegenerating(true);
    try {
      const data = await verificationSessionService.regenerateQuestions(
        sessionId,
        questionsCount,
        difficulty as "easy" | "medium" | "hard",
      );
      setSession(data);
      setIsRegenerateModalOpen(false);
    } catch (err) {
      setError(
        err instanceof Error ? err.message : "Ошибка перегенерации вопросов",
      );
      throw err;
    } finally {
      setIsRegenerating(false);
    }
  };

  if (loading) {
    return <LoadingPage />;
  }

  if (error) {
    return <ErrorDisplay title="Ошибка загрузки" message={error} />;
  }

  if (!session) {
    return (
      <ErrorDisplay
        title="Сессия не найдена"
        message="Сессия проверки не найдена"
      />
    );
  }

  const statusConfig = {
    Created: {
      label: "Создана",
      color: "gray",
      bgColor: "bg-gray-100",
      textColor: "text-gray-700",
    },
    InProgress: {
      label: "В процессе",
      color: "blue",
      bgColor: "bg-blue-100",
      textColor: "text-blue-700",
    },
    Completed: {
      label: "Завершена",
      color: "green",
      bgColor: "bg-green-100",
      textColor: "text-green-700",
    },
    Cancelled: {
      label: "Отменена",
      color: "red",
      bgColor: "bg-red-100",
      textColor: "text-red-700",
    },
  };

  const status = statusConfig[session.status as keyof typeof statusConfig];

  return (
    <div className="min-h-screen bg-gradient-to-br from-violet-50 via-purple-50 to-fuchsia-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200 sticky top-0 z-10">
        <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-4 flex items-center justify-between">
            <Link
              to={routes.testModuleGrading(courseId!, moduleId!, questionId)}
              className="inline-flex items-center gap-2 text-violet-600 hover:text-violet-700 font-medium transition-colors"
            >
              <IconArrowLeft className="w-5 h-5" />
              Назад к проверке
            </Link>
            <div className="flex items-center gap-3">
              <span
                className={`inline-flex items-center px-3 py-1 rounded-full text-xs font-medium ${status.bgColor} ${status.textColor}`}
              >
                {status.label}
              </span>
              <span className="text-sm text-gray-500">
                {session.questions.length} вопросов
              </span>
            </div>
          </div>
        </div>
      </header>

      <main className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Session Info */}
        <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden mb-8">
          <div className="p-6 border-b border-gray-100">
            <div className="flex items-center gap-3 mb-4">
              <div className="w-12 h-12 bg-gradient-to-br from-violet-500 to-purple-500 rounded-xl flex items-center justify-center">
                <IconBrain className="w-6 h-6 text-white" />
              </div>
              <div>
                <h1 className="text-xl font-bold text-gray-900">
                  Сессия ИИ-проверки знаний
                </h1>
                <p className="text-sm text-gray-500">
                  Создана: {new Date(session.createdAt).toLocaleString("ru-RU")}
                </p>
              </div>
            </div>

            {/* Stats */}
            <div className="grid grid-cols-3 gap-4">
              <div className="p-4 bg-violet-50 rounded-xl">
                <p className="text-xs text-violet-600 font-medium mb-1">
                  Количество вопросов
                </p>
                <p className="text-2xl font-bold text-violet-900">
                  {session.questionsCount}
                </p>
              </div>
              <div className="p-4 bg-purple-50 rounded-xl">
                <p className="text-xs text-purple-600 font-medium mb-1">
                  Сложность
                </p>
                <p className="text-lg font-bold text-purple-900 capitalize">
                  {session.difficulty === "easy" && "Лёгкая"}
                  {session.difficulty === "medium" && "Средняя"}
                  {session.difficulty === "hard" && "Сложная"}
                </p>
              </div>
              <div className="p-4 bg-fuchsia-50 rounded-xl">
                <p className="text-xs text-fuchsia-600 font-medium mb-1">
                  Статус
                </p>
                <p className={`text-lg font-bold ${status.textColor}`}>
                  {status.label}
                </p>
              </div>
            </div>
          </div>

          {/* Actions */}
          {session.status === "Created" && (
            <div className="p-6 bg-gray-50 border-t border-gray-100 flex items-center justify-between">
              <p className="text-sm text-gray-600">
                <IconFileText className="w-4 h-4 inline mr-2" />
                Сессия готова к началу. Вопросы сгенерированы и ждут вашей
                проверки.
              </p>
              <div className="flex gap-3">
                <Button
                  onClick={() => setIsRegenerateModalOpen(true)}
                  disabled={isRegenerating}
                  variant="secondary"
                  size="sm"
                >
                  <IconRefresh className="w-4 h-4" />
                  Перегенерировать
                </Button>
                <Button
                  onClick={handleCancel}
                  disabled={actionInProgress === "cancel"}
                  variant="secondary"
                  size="sm"
                >
                  <IconTrash className="w-4 h-4" />
                  Отменить
                </Button>
                <Button
                  onClick={handleStart}
                  disabled={actionInProgress === "start"}
                  variant="primary"
                  size="sm"
                >
                  <IconPlayerPlay className="w-4 h-4" />
                  Начать проверку
                </Button>
              </div>
            </div>
          )}

          {session.status === "InProgress" && (
            <div className="p-6 bg-blue-50 border-t border-gray-100 flex items-center justify-between">
              <div className="flex items-center gap-2 text-blue-700">
                <IconClock className="w-5 h-5" />
                <span className="text-sm font-medium">
                  Сессия активна. Завершите проверку, когда закончите.
                </span>
              </div>
              <div className="flex gap-3">
                <Button
                  onClick={handleCancel}
                  disabled={actionInProgress === "cancel"}
                  variant="secondary"
                  size="sm"
                >
                  <IconTrash className="w-4 h-4" />
                  Отменить
                </Button>
                <Button
                  onClick={handleComplete}
                  disabled={actionInProgress === "complete"}
                  variant="primary"
                  size="sm"
                >
                  <IconCheck className="w-4 h-4" />
                  Завершить
                </Button>
              </div>
            </div>
          )}

          {session.status === "Completed" && (
            <div className="p-6 bg-green-50 border-t border-gray-100">
              <div className="flex items-center gap-2 text-green-700">
                <IconCheck className="w-5 h-5" />
                <span className="text-sm font-medium">
                  Сессия завершена{" "}
                  {session.completedAt &&
                    new Date(session.completedAt).toLocaleString("ru-RU")}
                </span>
              </div>
            </div>
          )}

          {session.status === "Cancelled" && (
            <div className="p-6 bg-red-50 border-t border-gray-100">
              <div className="flex items-center gap-2 text-red-700">
                <IconX className="w-5 h-5" />
                <span className="text-sm font-medium">
                  Сессия была отменена
                </span>
              </div>
            </div>
          )}
        </div>

        {/* Questions List */}
        <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden">
          <div className="p-6 border-b border-gray-100">
            <h3 className="text-lg font-semibold text-gray-900">
              Сгенерированные вопросы
            </h3>
            <p className="text-sm text-gray-500 mt-1">
              Вопросы созданы ИИ на основе ответа студента и материалов уроков
            </p>
          </div>

          <div className="divide-y divide-gray-100">
            {session.questions.map((question, index) => (
              <QuestionCard
                key={question.id}
                question={question}
                index={index + 1}
              />
            ))}
          </div>
        </div>
      </main>

      {/* Regenerate Modal */}
      <VerificationSessionModal
        isOpen={isRegenerateModalOpen}
        onClose={() => setIsRegenerateModalOpen(false)}
        onCreateSession={handleRegenerateQuestions}
        isCreating={isRegenerating}
      />
    </div>
  );
}

interface QuestionCardProps {
  question: GeneratedQuestionDto;
  index: number;
}

function QuestionCard({ question, index }: QuestionCardProps) {
  const difficultyConfig = {
    easy: {
      label: "Лёгкий",
      color: "emerald",
      bg: "bg-emerald-50",
      text: "text-emerald-700",
    },
    medium: {
      label: "Средний",
      color: "amber",
      bg: "bg-amber-50",
      text: "text-amber-700",
    },
    hard: {
      label: "Сложный",
      color: "red",
      bg: "bg-red-50",
      text: "text-red-700",
    },
  };

  const diff =
    difficultyConfig[question.difficulty as keyof typeof difficultyConfig];

  return (
    <div className="p-6 hover:bg-gray-50 transition-colors">
      <div className="flex items-start gap-4">
        <div className="flex-shrink-0">
          <div className="w-10 h-10 bg-gradient-to-br from-violet-500 to-purple-500 rounded-xl flex items-center justify-center text-white font-bold">
            {index}
          </div>
        </div>
        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-3 mb-2">
            <p className="text-sm font-medium text-gray-900">{question.text}</p>
            <span
              className={`inline-flex items-center px-2 py-0.5 rounded text-xs font-medium ${diff.bg} ${diff.text}`}
            >
              {diff.label}
            </span>
          </div>

          {question.focusArea && (
            <p className="text-xs text-gray-500 mb-3">
              Область проверки: {question.focusArea}
            </p>
          )}

          {question.expectedKeywords.length > 0 && (
            <div className="flex flex-wrap gap-2">
              <span className="text-xs text-gray-500">
                Ожидаемые ключевые слова:
              </span>
              {question.expectedKeywords.map((keyword, idx) => (
                <span
                  key={idx}
                  className="inline-flex items-center px-2 py-1 rounded-md bg-gray-100 text-gray-700 text-xs font-medium"
                >
                  {keyword}
                </span>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
