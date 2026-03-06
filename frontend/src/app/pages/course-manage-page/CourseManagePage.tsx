import { useState, useEffect } from 'react';
import { useNavigate, useParams, Link } from 'react-router-dom';
import { useProfileStore } from '../../store/profile.store';
import { learningModulesService } from '../../../shared/api/services';
import { Button } from '../../../shared/ui/Button';
import { Input } from '../../../shared/ui/Input';
import { Card } from '../../../shared/ui/Card';
import { ErrorMessage } from '../../../shared/ui/ErrorMessage';
import {
  IconBook,
  IconArrowLeft,
  IconPlus,
  IconTrash,
  IconEdit,
  IconLayoutGrid,
} from '@tabler/icons-react';
import type { LearningModuleDto, CreateLearningModuleRequest } from '../../../shared/types';

interface ModuleFormData {
  name: string;
  moduleOrderNumber: string;
}

export const CourseManagePage = () => {
  const navigate = useNavigate();
  const { courseId } = useParams<{ courseId: string }>();
  const { authorCourses, fetchAuthorCourses, deleteCourse } = useProfileStore();

  const [modules, setModules] = useState<LearningModuleDto[]>([]);
  const [isLoadingModules, setIsLoadingModules] = useState(false);
  const [showModuleForm, setShowModuleForm] = useState(false);
  const [editingModuleId, setEditingModuleId] = useState<string | null>(null);
  const [moduleFormData, setModuleFormData] = useState<ModuleFormData>({
    name: '',
    moduleOrderNumber: '1',
  });
  const [error, setError] = useState<string | null>(null);

  const course = authorCourses.find((c) => c.id === courseId);

  useEffect(() => {
    fetchAuthorCourses();
  }, [fetchAuthorCourses]);

  useEffect(() => {
    if (courseId) {
      fetchModules();
    }
  }, [courseId]);

  const fetchModules = async () => {
    if (!courseId) return;
    setIsLoadingModules(true);
    setError(null);
    try {
      const data = await learningModulesService.getAllLearningModules(courseId, true);
      setModules(data as LearningModuleDto[]);
    } catch {
      setError('Ошибка загрузки модулей');
    } finally {
      setIsLoadingModules(false);
    }
  };

  const handleCreateModule = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!courseId) return;

    try {
      const data: CreateLearningModuleRequest = {
        name: moduleFormData.name,
        moduleOrderNumber: parseInt(moduleFormData.moduleOrderNumber, 10),
      };
      const newModule = await learningModulesService.createLearningModule(courseId, data);
      setModules([...modules, newModule as LearningModuleDto]);
      resetModuleForm();
    } catch {
      setError('Ошибка создания модуля');
    }
  };

  const handleUpdateModule = async (e: React.FormEvent, moduleId: string) => {
    e.preventDefault();
    if (!courseId) return;

    try {
      const data: CreateLearningModuleRequest = {
        name: moduleFormData.name,
        moduleOrderNumber: parseInt(moduleFormData.moduleOrderNumber, 10),
      };
      const updatedModule = await learningModulesService.updateLearningModule(
        courseId,
        moduleId,
        data
      );
      setModules(modules.map((m) => (m.id === moduleId ? (updatedModule as LearningModuleDto) : m)));
      resetModuleForm();
    } catch {
      setError('Ошибка обновления модуля');
    }
  };

  const handleDeleteModule = async (moduleId: string) => {
    if (!courseId) return;
    if (!confirm('Вы уверены, что хотите удалить этот модуль?')) return;

    try {
      await learningModulesService.deleteLearningModule(courseId, moduleId);
      setModules(modules.filter((m) => m.id !== moduleId));
    } catch {
      setError('Ошибка удаления модуля');
    }
  };

  const handleEditModule = (module: LearningModuleDto) => {
    setModuleFormData({
      name: module.name,
      moduleOrderNumber: module.moduleOrderNumber.toString(),
    });
    setEditingModuleId(module.id);
    setShowModuleForm(true);
  };

  const handleDeleteCourse = async () => {
    if (!courseId) return;
    if (!confirm('Вы уверены, что хотите удалить этот курс?')) return;

    try {
      await deleteCourse(courseId);
      navigate('/profile');
    } catch {
      setError('Ошибка удаления курса');
    }
  };

  const resetModuleForm = () => {
    setModuleFormData({
      name: '',
      moduleOrderNumber: '1',
    });
    setEditingModuleId(null);
    setShowModuleForm(false);
    setError(null);
  };

  const handleCancel = () => {
    navigate('/profile');
  };

  if (!course) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50 flex items-center justify-center">
        <div className="text-center">
          <h2 className="text-xl font-bold text-gray-900">Курс не найден</h2>
          <Button onClick={handleCancel} className="mt-4">
            Назад к профилю
          </Button>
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
              Назад к профилю
            </button>

            <div className="flex items-start justify-between">
              <div className="flex items-center gap-3">
                <div className="inline-flex items-center justify-center w-12 h-12 bg-gradient-to-br from-blue-500 to-indigo-500 rounded-xl shadow-lg">
                  <IconBook className="w-6 h-6 text-white" />
                </div>
                <div>
                  <h2 className="text-2xl font-bold text-gray-900">{course.name}</h2>
                  <p className="text-sm text-gray-500">{course.description}</p>
                </div>
              </div>
              <div className="flex gap-2">
                <Link
                  to={`/courses/${courseId}`}
                  className="inline-flex items-center gap-2 px-4 py-2 border border-gray-300 text-gray-700 font-medium rounded-lg hover:bg-gray-50 transition-colors"
                >
                  Просмотр
                </Link>
                <Button
                  variant="outline"
                  onClick={handleDeleteCourse}
                  className="text-red-600 border-red-300 hover:bg-red-50"
                >
                  <IconTrash className="w-4 h-4" />
                </Button>
              </div>
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {error && <ErrorMessage message={error} />}

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Modules List */}
          <div className="lg:col-span-2">
            <div className="bg-white/80 backdrop-blur-lg rounded-2xl shadow-xl border border-white/20 p-6">
              <div className="flex items-center justify-between mb-6">
                <div className="flex items-center gap-3">
                  <div className="inline-flex items-center justify-center w-10 h-10 bg-gradient-to-br from-indigo-500 to-purple-500 rounded-lg shadow-md">
                    <IconLayoutGrid className="w-5 h-5 text-white" />
                  </div>
                  <div>
                    <h3 className="text-xl font-bold text-gray-900">Модули курса</h3>
                    <p className="text-sm text-gray-500">
                      {modules.length} {modules.length === 1 ? 'модуль' : modules.length >= 2 && modules.length <= 4 ? 'модуля' : 'модулей'}
                    </p>
                  </div>
                </div>
                <Button
                  size="sm"
                  onClick={() => {
                    resetModuleForm();
                    setShowModuleForm(!showModuleForm);
                  }}
                >
                  <IconPlus className="w-4 h-4" />
                  Добавить модуль
                </Button>
              </div>

              {isLoadingModules ? (
                <div className="text-center py-12">
                  <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-indigo-600"></div>
                </div>
              ) : modules.length === 0 ? (
                <div className="text-center py-12">
                  <div className="inline-flex items-center justify-center w-16 h-16 bg-gray-100 rounded-full mb-4">
                    <IconLayoutGrid className="w-8 h-8 text-gray-400" />
                  </div>
                  <h4 className="text-lg font-medium text-gray-900 mb-2">
                    Нет модулей
                  </h4>
                  <p className="text-gray-500">
                    Добавьте первый модуль для начала наполнения курса
                  </p>
                </div>
              ) : (
                <div className="space-y-3">
                  {modules.map((module, index) => (
                    <div
                      key={module.id}
                      className="group flex items-center justify-between p-4 bg-white rounded-xl border border-gray-200 hover:border-indigo-300 hover:shadow-md transition-all"
                    >
                      <div className="flex items-center gap-4">
                        <div className="inline-flex items-center justify-center w-8 h-8 bg-indigo-100 text-indigo-600 rounded-lg text-sm font-bold">
                          {index + 1}
                        </div>
                        <div>
                          <h4 className="font-medium text-gray-900">{module.name}</h4>
                          <p className="text-sm text-gray-500">
                            {module.lessons?.length || 0} уроков
                          </p>
                        </div>
                      </div>
                      <div className="flex items-center gap-2 opacity-0 group-hover:opacity-100 transition-opacity">
                        <button
                          onClick={() => handleEditModule(module)}
                          className="p-2 text-gray-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg transition-colors"
                        >
                          <IconEdit className="w-4 h-4" />
                        </button>
                        <button
                          onClick={() => handleDeleteModule(module.id)}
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

          {/* Module Form */}
          {showModuleForm && (
            <div className="lg:col-span-1">
              <Card className="sticky top-24">
                <h3 className="text-lg font-bold text-gray-900 mb-4">
                  {editingModuleId ? 'Редактировать модуль' : 'Новый модуль'}
                </h3>

                <form onSubmit={editingModuleId ? (e) => handleUpdateModule(e, editingModuleId) : handleCreateModule} className="space-y-4">
                  <Input
                    label="Название модуля"
                    value={moduleFormData.name}
                    onChange={(e) =>
                      setModuleFormData((prev) => ({ ...prev, name: e.target.value }))
                    }
                    placeholder="Введение в тему"
                    required
                  />

                  <Input
                    label="Порядковый номер"
                    type="number"
                    min="1"
                    value={moduleFormData.moduleOrderNumber}
                    onChange={(e) =>
                      setModuleFormData((prev) => ({ ...prev, moduleOrderNumber: e.target.value }))
                    }
                    required
                  />

                  <div className="flex gap-2 pt-4">
                    <Button type="submit" fullWidth>
                      {editingModuleId ? 'Сохранить' : 'Создать'}
                    </Button>
                    <Button
                      type="button"
                      variant="outline"
                      onClick={resetModuleForm}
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
