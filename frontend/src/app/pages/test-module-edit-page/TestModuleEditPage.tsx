import { useState, useEffect } from "react";
import { useNavigate, useParams, Link } from "react-router-dom";
import { testModulesService } from "../../../shared/api/services";
import { routes } from "../../../shared/types/routes";
import { Button } from "../../../shared/ui/Button";
import { Input } from "../../../shared/ui/Input";
import { Card } from "../../../shared/ui/Card";
import { ErrorMessage } from "../../../shared/ui/ErrorMessage";
import { LoadingPage } from "../../../shared/ui/LoadingSpinner";
import { NotFoundDisplay } from "../../../shared/ui/ErrorDisplay";
import { QuestionLessonsEditor } from "./QuestionLessonsEditor";
import {
  IconArrowLeft,
  IconPlus,
  IconTrash,
  IconEdit,
  IconTestPipe,
  IconCheck,
  IconClipboardCheck,
} from "@tabler/icons-react";
import type {
  TestModuleDto,
  QuestionDto,
  CreateQuestionRequest,
  UpdateQuestionRequest,
} from "../../../shared/types";

interface QuestionFormData {
  questionText: string;
  rightAnswer: string;
  isOpenEnded: boolean;
}

export const TestModuleEditPage = () => {
  const navigate = useNavigate();
  const { courseId, moduleId } = useParams<{
    courseId: string;
    moduleId: string;
  }>();

  const [module, setModule] = useState<TestModuleDto | null>(null);
  const [questions, setQuestions] = useState<QuestionDto[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [showQuestionForm, setShowQuestionForm] = useState(false);
  const [editingQuestionId, setEditingQuestionId] = useState<string | null>(
    null,
  );
  const [questionFormData, setQuestionFormData] = useState<QuestionFormData>({
    questionText: "",
    rightAnswer: "",
    isOpenEnded: false,
  });
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (courseId && moduleId) {
      fetchModuleData();
    }
  }, [courseId, moduleId]);

  const fetchModuleData = async () => {
    if (!courseId || !moduleId) return;
    setIsLoading(true);
    setError(null);
    try {
      const [moduleData, questionsData] = await Promise.all([
        testModulesService.getTestModule(courseId, moduleId, true),
        testModulesService.getAllQuestions(courseId, moduleId, true),
      ]);
      setModule(moduleData as TestModuleDto);
      setQuestions(questionsData as QuestionDto[]);
    } catch {
      setError("Ошибка загрузки данных тестового модуля");
    } finally {
      setIsLoading(false);
    }
  };

  const handleCreateQuestion = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!courseId || !moduleId) return;

    try {
      const data: CreateQuestionRequest = {
        questionText: questionFormData.questionText,
        rightAnswer: questionFormData.rightAnswer || undefined,
        isOpenEnded: questionFormData.isOpenEnded,
      };
      const newQuestion = await testModulesService.createQuestion(
        courseId,
        moduleId,
        data,
      );
      setQuestions([...questions, newQuestion]);
      resetQuestionForm();
    } catch {
      setError("Ошибка создания вопроса");
    }
  };

  const handleUpdateQuestion = async (
    e: React.FormEvent,
    questionId: string,
  ) => {
    e.preventDefault();
    if (!courseId || !moduleId) return;

    try {
      const data: UpdateQuestionRequest = {
        questionId: questionId,
        questionText: questionFormData.questionText,
        rightAnswer: questionFormData.rightAnswer || undefined,
        isOpenEnded: questionFormData.isOpenEnded,
      };
      const updatedQuestion = await testModulesService.updateQuestion(
        courseId,
        moduleId,
        data,
      );
      setQuestions(
        questions.map((q) => (q.id === questionId ? updatedQuestion : q)),
      );
      resetQuestionForm();
    } catch {
      setError("Ошибка обновления вопроса");
    }
  };

  const handleDeleteQuestion = async (questionId: string) => {
    if (!courseId || !moduleId) return;
    if (!confirm("Вы уверены, что хотите удалить этот вопрос?")) return;

    try {
      await testModulesService.deleteQuestion(courseId, moduleId, questionId);
      setQuestions(questions.filter((q) => q.id !== questionId));
    } catch {
      setError("Ошибка удаления вопроса");
    }
  };

  const handleEditQuestion = (question: QuestionDto) => {
    setQuestionFormData({
      questionText: question.questionText,
      rightAnswer: question.rightAnswer || "",
      isOpenEnded: question.isOpenEnded,
    });
    setEditingQuestionId(question.id);
    setShowQuestionForm(true);
  };

  const resetQuestionForm = () => {
    setQuestionFormData({
      questionText: "",
      rightAnswer: "",
      isOpenEnded: false,
    });
    setEditingQuestionId(null);
    setShowQuestionForm(false);
    setError(null);
  };

  const handleCancel = () => {
    navigate(`/profile/courses/${courseId}`);
  };

  if (!module) {
    if (isLoading) {
      return <LoadingPage />;
    }
    return (
      <NotFoundDisplay
        title="Тестовый модуль не найден"
        message="Запрошенный тестовый модуль не существует"
      />
    );
  }

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-6">
            <button
              onClick={handleCancel}
              className="inline-flex items-center gap-2 text-gray-600 hover:text-gray-900 font-medium transition-colors mb-4"
            >
              <IconArrowLeft className="w-4 h-4" />
              Назад к курсу
            </button>

            <div className="flex items-start justify-between">
              <div className="flex items-center gap-3">
                <div className="inline-flex items-center justify-center w-12 h-12 bg-gradient-to-br from-emerald-500 to-teal-500 rounded-xl shadow-lg">
                  <IconTestPipe className="w-6 h-6 text-white" />
                </div>
                <div>
                  <h2 className="text-2xl font-bold text-gray-900">
                    {module.name}
                  </h2>
                  <p className="text-sm text-gray-500">
                    Максимум попыток: {module.maxAttempts} | Вопросов:{" "}
                    {questions.length}
                  </p>
                </div>
              </div>
              <Link
                to={routes.profileCourse(courseId!)}
                className="inline-flex items-center gap-2 px-4 py-2 border border-gray-300 text-gray-700 font-medium rounded-lg hover:bg-gray-50 transition-colors"
              >
                К управлению курсом
              </Link>
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {error && <ErrorMessage message={error} />}

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Questions List */}
          <div className="lg:col-span-2">
            <div className="bg-white/80 backdrop-blur-lg rounded-2xl shadow-xl border border-white/20 p-6">
              <div className="flex items-center justify-between mb-6">
                <div className="flex items-center gap-3">
                  <div className="inline-flex items-center justify-center w-10 h-10 bg-gradient-to-br from-emerald-500 to-teal-500 rounded-lg shadow-md">
                    <IconCheck className="w-5 h-5 text-white" />
                  </div>
                  <div>
                    <h3 className="text-xl font-bold text-gray-900">
                      Вопросы теста
                    </h3>
                    <p className="text-sm text-gray-500">
                      {questions.length}{" "}
                      {questions.length === 1
                        ? "вопрос"
                        : questions.length >= 2 && questions.length <= 4
                          ? "вопроса"
                          : "вопросов"}
                    </p>
                  </div>
                </div>
                <Button
                  size="sm"
                  variant="outline"
                  onClick={() => {
                    resetQuestionForm();
                    setShowQuestionForm(!showQuestionForm);
                  }}
                  className="border-emerald-300 text-emerald-700 hover:bg-emerald-50"
                >
                  <IconPlus className="w-4 h-4" />
                  Добавить вопрос
                </Button>
              </div>

              {isLoading ? (
                <div className="text-center py-12">
                  <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-emerald-600"></div>
                </div>
              ) : questions.length === 0 ? (
                <div className="text-center py-12">
                  <div className="inline-flex items-center justify-center w-16 h-16 bg-gray-100 rounded-full mb-4">
                    <IconCheck className="w-8 h-8 text-gray-400" />
                  </div>
                  <h4 className="text-lg font-medium text-gray-900 mb-2">
                    Нет вопросов
                  </h4>
                  <p className="text-gray-500">
                    Добавьте первый вопрос для начала наполнения теста
                  </p>
                </div>
              ) : (
                <div className="space-y-3">
                  {questions.map((question, index) => (
                    <div key={question.id}>
                      <div className="group flex items-center gap-4 p-4 bg-white rounded-xl border border-gray-200 hover:border-emerald-300 hover:shadow-md transition-all">
                        <div className="inline-flex items-center justify-center w-8 h-8 bg-emerald-100 text-emerald-600 rounded-lg text-sm font-bold flex-shrink-0">
                          {index + 1}
                        </div>
                        <div className="flex-1 min-w-0">
                          <div className="flex items-center gap-2">
                            <h4 className="font-medium text-gray-900 truncate">
                              {question.questionText}
                            </h4>
                            {question.isOpenEnded && (
                              <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-amber-100 text-amber-800 flex-shrink-0">
                                Открытый
                              </span>
                            )}
                          </div>
                          {!question.isOpenEnded && (
                            <p className="text-sm text-emerald-600 font-medium truncate">
                              Ответ: {question.rightAnswer}
                            </p>
                          )}
                        </div>
                        <div className="flex items-center gap-2 opacity-0 group-hover:opacity-100 transition-opacity flex-shrink-0 w-[108px] justify-end">
                          {question.isOpenEnded && (
                            <Link
                              to={routes.testModuleGrading(
                                courseId!,
                                moduleId!,
                                question.id,
                              )}
                              className="p-2 text-amber-600 hover:bg-amber-50 rounded-lg transition-colors"
                              title="Проверить ответы"
                            >
                              <IconClipboardCheck className="w-4 h-4" />
                            </Link>
                          )}
                          <button
                            onClick={() => handleEditQuestion(question)}
                            className="p-2 text-gray-400 hover:text-emerald-600 hover:bg-emerald-50 rounded-lg transition-colors"
                          >
                            <IconEdit className="w-4 h-4" />
                          </button>
                          <button
                            onClick={() => handleDeleteQuestion(question.id)}
                            className="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors"
                          >
                            <IconTrash className="w-4 h-4" />
                          </button>
                        </div>
                      </div>
                      {question.isOpenEnded && (
                        <QuestionLessonsEditor
                          courseId={courseId!}
                          moduleId={moduleId!}
                          questionId={question.id}
                        />
                      )}
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>

          {/* Question Form */}
          {showQuestionForm && (
            <div className="lg:col-span-1">
              <Card className="sticky top-24">
                <h3 className="text-lg font-bold text-gray-900 mb-4">
                  {editingQuestionId ? "Редактировать вопрос" : "Новый вопрос"}
                </h3>

                <form
                  onSubmit={
                    editingQuestionId
                      ? (e) => handleUpdateQuestion(e, editingQuestionId)
                      : handleCreateQuestion
                  }
                  className="space-y-4"
                >
                  <Input
                    label="Текст вопроса"
                    value={questionFormData.questionText}
                    onChange={(e) =>
                      setQuestionFormData((prev) => ({
                        ...prev,
                        questionText: e.target.value,
                      }))
                    }
                    placeholder="Что такое..."
                    required
                    className="break-all"
                  />

                  <div className="flex items-center gap-2">
                    <input
                      type="checkbox"
                      id="isOpenEnded"
                      checked={questionFormData.isOpenEnded}
                      onChange={(e) =>
                        setQuestionFormData((prev) => ({
                          ...prev,
                          isOpenEnded: e.target.checked,
                        }))
                      }
                      className="w-4 h-4 text-emerald-600 rounded border-gray-300 focus:ring-emerald-500"
                    />
                    <label
                      htmlFor="isOpenEnded"
                      className="text-sm font-medium text-gray-700"
                    >
                      Вопрос с открытым ответом (проверяется автором)
                    </label>
                  </div>

                  <Input
                    label="Правильный ответ"
                    value={questionFormData.rightAnswer}
                    onChange={(e) =>
                      setQuestionFormData((prev) => ({
                        ...prev,
                        rightAnswer: e.target.value,
                      }))
                    }
                    placeholder="Правильный ответ"
                    title={
                      questionFormData.isOpenEnded
                        ? "Не доступен для вопросов с открытым ответом"
                        : undefined
                    }
                    required={!questionFormData.isOpenEnded}
                    disabled={questionFormData.isOpenEnded}
                    className="break-all"
                  />

                  <div className="flex gap-2 pt-4">
                    <Button
                      type="submit"
                      fullWidth
                      variant="outline"
                      className="border-emerald-300 text-emerald-700 hover:bg-emerald-50"
                    >
                      {editingQuestionId ? "Сохранить" : "Добавить"}
                    </Button>
                    <Button
                      type="button"
                      variant="outline"
                      onClick={resetQuestionForm}
                      fullWidth
                    >
                      Отмена
                    </Button>
                  </div>
                </form>
              </Card>
            </div>
          )}
        </div>
      </main>
    </div>
  );
};
