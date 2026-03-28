import { useState, useEffect } from "react";
import { useNavigate, useParams, Link } from "react-router-dom";
import {
  learningModulesService,
  lessonsService,
} from "../../../shared/api/services";
import { Button } from "../../../shared/ui/Button";
import { Input } from "../../../shared/ui/Input";
import { Card } from "../../../shared/ui/Card";
import { ErrorMessage } from "../../../shared/ui/ErrorMessage";
import { routes } from "../../../shared/types/routes";
import {
  IconArrowLeft,
  IconPlus,
  IconTrash,
  IconEdit,
  IconBook,
  IconFileText,
} from "@tabler/icons-react";
import type {
  LearningModuleDto,
  LessonDto,
  CreateLessonRequest,
  UpdateLessonRequest,
} from "../../../shared/types";

interface LessonFormData {
  name: string;
  text: string;
}

export const LearningModuleEditPage = () => {
  const navigate = useNavigate();
  const { courseId, moduleId } = useParams<{
    courseId: string;
    moduleId: string;
  }>();

  const [module, setModule] = useState<LearningModuleDto | null>(null);
  const [lessons, setLessons] = useState<LessonDto[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [showLessonForm, setShowLessonForm] = useState(false);
  const [editingLessonId, setEditingLessonId] = useState<string | null>(null);
  const [lessonFormData, setLessonFormData] = useState<LessonFormData>({
    name: "",
    text: "",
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
      const [moduleData, lessonsData] = await Promise.all([
        learningModulesService.getLearningModule(courseId, moduleId, true),
        learningModulesService.getAllLessons(courseId, moduleId, true),
      ]);
      setModule(moduleData as LearningModuleDto);
      setLessons(lessonsData as LessonDto[]);
    } catch (err) {
      console.error("Error loading data:", err);
      setError("Ошибка загрузки данных учебного модуля");
    } finally {
      setIsLoading(false);
    }
  };

  const handleCreateLesson = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!courseId || !moduleId) return;

    try {
      const data: CreateLessonRequest = {
        name: lessonFormData.name,
        text: lessonFormData.text || undefined,
      };
      const newLesson = await lessonsService.createLesson(
        courseId,
        moduleId,
        data,
      );
      setLessons([...lessons, newLesson as LessonDto]);
      resetLessonForm();
    } catch {
      setError("Ошибка создания урока");
    }
  };

  const handleUpdateLesson = async (e: React.FormEvent, lessonId: string) => {
    e.preventDefault();
    if (!courseId || !moduleId) return;

    try {
      const data: UpdateLessonRequest = {
        name: lessonFormData.name,
        text: lessonFormData.text,
      };
      const updatedLesson = await lessonsService.updateLesson(
        courseId,
        moduleId,
        lessonId,
        data,
      );
      setLessons(
        lessons.map((l) =>
          l.id === lessonId ? (updatedLesson as LessonDto) : l,
        ),
      );
      resetLessonForm();
    } catch {
      setError("Ошибка обновления урока");
    }
  };

  const handleDeleteLesson = async (lessonId: string) => {
    if (!courseId || !moduleId) return;
    if (!confirm("Вы уверены, что хотите удалить этот урок?")) return;

    try {
      await lessonsService.deleteLesson(courseId, moduleId, lessonId);
      setLessons(lessons.filter((l) => l.id !== lessonId));
    } catch {
      setError("Ошибка удаления урока");
    }
  };

  const handleEditLesson = (lesson: LessonDto) => {
    setLessonFormData({
      name: lesson.name,
      text: lesson.text || "",
    });
    setEditingLessonId(lesson.id);
    setShowLessonForm(true);
  };

  const resetLessonForm = () => {
    setLessonFormData({
      name: "",
      text: "",
    });
    setEditingLessonId(null);
    setShowLessonForm(false);
    setError(null);
  };

  const handleCancel = () => {
    navigate(`/profile/courses/${courseId}`);
  };

  if (!module) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50 flex items-center justify-center">
        <div className="text-center">
          {isLoading ? (
            <div className="inline-block animate-spin rounded-full h-12 w-12 border-b-2 border-indigo-600"></div>
          ) : (
            <>
              <h2 className="text-xl font-bold text-gray-900">
                Учебный модуль не найден
              </h2>
              <Button onClick={handleCancel} className="mt-4">
                Назад к курсу
              </Button>
            </>
          )}
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200">
        <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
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
                <div className="inline-flex items-center justify-center w-12 h-12 bg-gradient-to-br from-indigo-500 to-purple-500 rounded-xl shadow-lg">
                  <IconBook className="w-6 h-6 text-white" />
                </div>
                <div>
                  <h2 className="text-2xl font-bold text-gray-900">
                    {module.name}
                  </h2>
                  <p className="text-sm text-gray-500">
                    Уроков: {lessons.length}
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
      <main className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {error && <ErrorMessage message={error} />}

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Lessons List */}
          <div className="lg:col-span-2">
            <div className="bg-white/80 backdrop-blur-lg rounded-2xl shadow-xl border border-white/20 p-6">
              <div className="flex items-center justify-between mb-6">
                <div className="flex items-center gap-3">
                  <div className="inline-flex items-center justify-center w-10 h-10 bg-gradient-to-br from-indigo-500 to-purple-500 rounded-lg shadow-md">
                    <IconFileText className="w-5 h-5 text-white" />
                  </div>
                  <div>
                    <h3 className="text-xl font-bold text-gray-900">
                      Уроки модуля
                    </h3>
                    <p className="text-sm text-gray-500">
                      {lessons.length}{" "}
                      {lessons.length === 1
                        ? "урок"
                        : lessons.length >= 2 && lessons.length <= 4
                          ? "урока"
                          : "уроков"}
                    </p>
                  </div>
                </div>
                <Button
                  size="sm"
                  variant="outline"
                  onClick={() => {
                    resetLessonForm();
                    setShowLessonForm(!showLessonForm);
                  }}
                  className="border-indigo-300 text-indigo-700 hover:bg-indigo-50"
                >
                  <IconPlus className="w-4 h-4" />
                  Добавить урок
                </Button>
              </div>

              {isLoading ? (
                <div className="text-center py-12">
                  <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-indigo-600"></div>
                </div>
              ) : lessons.length === 0 ? (
                <div className="text-center py-12">
                  <div className="inline-flex items-center justify-center w-16 h-16 bg-gray-100 rounded-full mb-4">
                    <IconFileText className="w-8 h-8 text-gray-400" />
                  </div>
                  <h4 className="text-lg font-medium text-gray-900 mb-2">
                    Нет уроков
                  </h4>
                  <p className="text-gray-500">
                    Добавьте первый урок для начала наполнения модуля
                  </p>
                </div>
              ) : (
                <div className="space-y-3">
                  {lessons.map((lesson, index) => (
                    <div
                      key={lesson.id}
                      className="group flex items-center justify-between p-4 bg-white rounded-xl border border-gray-200 hover:border-indigo-300 hover:shadow-md transition-all"
                    >
                      <div className="flex items-center gap-4 flex-1">
                        <div className="inline-flex items-center justify-center w-8 h-8 bg-indigo-100 text-indigo-600 rounded-lg text-sm font-bold flex-shrink-0">
                          {index + 1}
                        </div>
                        <div className="flex-1 min-w-0">
                          <h4 className="font-medium text-gray-900 truncate">
                            {lesson.name}
                          </h4>
                          <p className="text-sm text-gray-500 truncate">
                            {lesson.text
                              ? lesson.text.slice(0, 100) +
                                (lesson.text.length > 100 ? "..." : "")
                              : "Нет текста"}
                          </p>
                        </div>
                      </div>
                      <div className="flex items-center gap-2 opacity-0 group-hover:opacity-100 transition-opacity flex-shrink-0">
                        <button
                          onClick={() => handleEditLesson(lesson)}
                          className="p-2 text-gray-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg transition-colors"
                        >
                          <IconEdit className="w-4 h-4" />
                        </button>
                        <button
                          onClick={() => handleDeleteLesson(lesson.id)}
                          className="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors"
                        >
                          <IconTrash className="w-4 h-4" />
                        </button>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>

          {/* Lesson Form */}
          {showLessonForm && (
            <div className="lg:col-span-1">
              <Card className="sticky top-24">
                <h3 className="text-lg font-bold text-gray-900 mb-4">
                  {editingLessonId ? "Редактировать урок" : "Новый урок"}
                </h3>

                <form
                  onSubmit={
                    editingLessonId
                      ? (e) => handleUpdateLesson(e, editingLessonId)
                      : handleCreateLesson
                  }
                  className="space-y-4"
                >
                  <Input
                    label="Название урока"
                    value={lessonFormData.name}
                    onChange={(e) =>
                      setLessonFormData((prev) => ({
                        ...prev,
                        name: e.target.value,
                      }))
                    }
                    placeholder="Введение"
                    required
                  />

                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">
                      Текст урока
                    </label>
                    <textarea
                      value={lessonFormData.text}
                      onChange={(e) =>
                        setLessonFormData((prev) => ({
                          ...prev,
                          text: e.target.value,
                        }))
                      }
                      placeholder="Введите текст урока..."
                      required
                      rows={8}
                      className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 transition-colors resize-none"
                    />
                  </div>

                  <div className="flex gap-2 pt-4">
                    <Button
                      type="submit"
                      fullWidth
                      variant="outline"
                      className="border-indigo-300 text-indigo-700 hover:bg-indigo-50"
                    >
                      {editingLessonId ? "Сохранить" : "Добавить"}
                    </Button>
                    <Button
                      type="button"
                      variant="outline"
                      onClick={resetLessonForm}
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
