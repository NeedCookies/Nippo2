import { useState, useEffect } from 'react';
import { useNavigate, useParams, Link } from 'react-router-dom';
import { useProfileStore } from '../../store/profile.store';
import { learningModulesService, testModulesService } from '../../../shared/api/services';
import { Button } from '../../../shared/ui/Button';
import { Input } from '../../../shared/ui/Input';
import { Card } from '../../../shared/ui/Card';
import { ErrorMessage } from '../../../shared/ui/ErrorMessage';
import { useConfirm } from '../../../shared/hooks/useConfirm';
import { routes } from '../../../shared/types/routes';
import {
  IconBook,
  IconArrowLeft,
  IconPlus,
  IconTrash,
  IconEdit,
  IconLayoutGrid,
  IconTestPipe,
  IconEye,
  IconEyeOff,
} from '@tabler/icons-react';
import type { 
  LearningModuleDto, 
  TestModuleDto, 
  CreateLearningModuleRequest, 
  CreateTestModuleRequest 
} from '../../../shared/types';

interface ModuleFormData {
  name: string;
  moduleOrderNumber: string;
}

interface TestModuleFormData {
  name: string;
  maxAttempts: string;
}

type ModuleType = 'learning' | 'test';

interface UnifiedModule {
  id: string;
  name: string;
  type: ModuleType;
  orderNumber: number;
  lessonsCount?: number;
  questionsCount?: number;
  maxAttempts?: number;
}

export const CourseManagePage = () => {
  const navigate = useNavigate();
  const { courseId } = useParams<{ courseId: string }>();
  const { authorCourses, fetchAuthorCourses, deleteCourse, publishCourse, unpublishCourse } = useProfileStore();
  const { ConfirmDialog, confirm } = useConfirm();

  const [learningModules, setLearningModules] = useState<LearningModuleDto[]>([]);
  const [testModules, setTestModules] = useState<TestModuleDto[]>([]);
  const [isLoadingModules, setIsLoadingModules] = useState(false);
  const [showModuleForm, setShowModuleForm] = useState<ModuleType | null>(null);
  const [moduleFormData, setModuleFormData] = useState<ModuleFormData>({
    name: '',
    moduleOrderNumber: '1',
  });
  const [testModuleFormData, setTestModuleFormData] = useState<TestModuleFormData>({
    name: '',
    maxAttempts: '3',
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
      const [learningData, testData] = await Promise.all([
        learningModulesService.getAllLearningModules(courseId, true),
        testModulesService.getAllTestModules(courseId, true),
      ]);
      setLearningModules(learningData as LearningModuleDto[]);
      setTestModules(testData as TestModuleDto[]);
    } catch {
      setError('Ошибка загрузки модулей');
    } finally {
      setIsLoadingModules(false);
    }
  };

  const handleCreateLearningModule = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!courseId) return;

    try {
      const data: CreateLearningModuleRequest = {
        name: moduleFormData.name
      };
      const newModule = await learningModulesService.createLearningModule(courseId, data);
      setLearningModules([...learningModules, newModule as LearningModuleDto]);
      resetLearningModuleForm();
    } catch {
      setError('Ошибка создания модуля');
    }
  };

  const handleDeleteLearningModule = async (moduleId: string) => {
    if (!courseId) return;
    const confirmed = await confirm({
      title: 'Удалить модуль?',
      message: 'Это действие нельзя отменить. Модуль будет удалён навсегда.',
      confirmText: 'Удалить',
      variant: 'danger',
    });
    if (!confirmed) return;

    try {
      await learningModulesService.deleteLearningModule(courseId, moduleId);
      setLearningModules(learningModules.filter((m) => m.id !== moduleId));
    } catch {
      setError('Ошибка удаления модуля');
    }
  };

  const handleCreateTestModule = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!courseId) return;

    try {
      const data: CreateTestModuleRequest = {
        name: testModuleFormData.name,
        maxAttempts: parseInt(testModuleFormData.maxAttempts, 10),
      };
      const newModule = await testModulesService.createTestModule(courseId, data);
      setTestModules([...testModules, newModule as TestModuleDto]);
      resetTestModuleForm();
    } catch {
      setError('Ошибка создания тестового модуля');
    }
  };

  const handleDeleteTestModule = async (moduleId: string) => {
    if (!courseId) return;
    const confirmed = await confirm({
      title: 'Удалить модуль?',
      message: 'Это действие нельзя отменить. Модуль будет удалён навсегда.',
      confirmText: 'Удалить',
      variant: 'danger',
    });
    if (!confirmed) return;

    try {
      await testModulesService.deleteTestModule(courseId, moduleId);
      setTestModules(testModules.filter((m) => m.id !== moduleId));
    } catch {
      setError('Ошибка удаления модуля');
    }
  };

  const handleDeleteCourse = async () => {
    if (!courseId) return;
    const confirmed = await confirm({
      title: 'Удалить курс?',
      message: 'Это действие нельзя отменить. Курс будет удалён навсегда.',
      confirmText: 'Удалить',
      variant: 'danger',
    });
    if (!confirmed) return;

    try {
      await deleteCourse(courseId);
      navigate('/profile');
    } catch {
      setError('Ошибка удаления курса');
    }
  };

  const handlePublish = async () => {
    if (!courseId) return;
    const confirmed = await confirm({
      title: 'Опубликовать курс?',
      message: 'После публикации курс станет видимым для всех пользователей.',
      confirmText: 'Опубликовать',
      variant: 'info',
    });
    if (!confirmed) return;

    try {
      await publishCourse(courseId);
      await fetchAuthorCourses();
    } catch {
      setError('Ошибка публикации курса');
    }
  };

  const handleUnpublish = async () => {
    if (!courseId) return;
    const confirmed = await confirm({
      title: 'Скрыть курс?',
      message: 'Курс будет скрыт из общего доступа. Вы сможете опубликовать его снова.',
      confirmText: 'Скрыть',
      variant: 'warning',
    });
    if (!confirmed) return;

    try {
      await unpublishCourse(courseId);
      await fetchAuthorCourses();
    } catch {
      setError('Ошибка скрытия курса');
    }
  };

  const resetLearningModuleForm = () => {
    setModuleFormData({
      name: '',
      moduleOrderNumber: '1',
    });
    setShowModuleForm(null);
    setError(null);
  };

  const resetTestModuleForm = () => {
    setTestModuleFormData({
      name: '',
      maxAttempts: '3',
    });
    setShowModuleForm(null);
    setError(null);
  };

  const handleCancel = () => {
    navigate('/profile');
  };

  // Объединяем модули в один список с общей сортировкой по orderNumber
  const unifiedModules: UnifiedModule[] = [
    ...learningModules.map(m => ({
      id: m.id,
      name: m.name,
      type: 'learning' as ModuleType,
      orderNumber: m.moduleOrderNumber,
      lessonsCount: m.lessons?.length || 0,
    })),
    ...testModules.map(m => ({
      id: m.id,
      name: m.name,
      type: 'test' as ModuleType,
      orderNumber: m.moduleOrderNumber,
      questionsCount: m.questions?.length || 0,
      maxAttempts: m.maxAttempts,
    })),
  ].sort((a, b) => a.orderNumber - b.orderNumber);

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
                  <div className="flex items-center gap-2">
                    <h2 className="text-2xl font-bold text-gray-900">{course.name}</h2>
                    {course.isPublished && (
                      <span className="inline-flex items-center gap-1 px-2 py-0.5 bg-green-100 text-green-700 text-xs font-medium rounded-full">
                        <IconEye className="w-3 h-3" />
                        Опубликован
                      </span>
                    )}
                    {!course.isPublished && (
                      <span className="inline-flex items-center gap-1 px-2 py-0.5 bg-gray-100 text-gray-500 text-xs font-medium rounded-full">
                        <IconEyeOff className="w-3 h-3" />
                        Скрыт
                      </span>
                    )}
                  </div>
                  <p className="text-sm text-gray-500">{course.description}</p>
                </div>
              </div>
              <div className="flex gap-2">
                <Link
                  to={routes.courseDetail(courseId!)}
                  className="inline-flex items-center gap-2 px-4 py-2 border border-gray-300 text-gray-700 font-medium rounded-lg hover:bg-gray-50 transition-colors"
                >
                  Просмотр
                </Link>
                {course.isPublished ? (
                  <Button
                    variant="outline"
                    onClick={handleUnpublish}
                    className="text-amber-600 border-amber-300 hover:bg-amber-50"
                  >
                    <IconEyeOff className="w-4 h-4" />
                    Скрыть
                  </Button>
                ) : (
                  <Button
                    onClick={handlePublish}
                    className="bg-green-600 hover:bg-green-700"
                  >
                    <IconEye className="w-4 h-4" />
                    Опубликовать
                  </Button>
                )}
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
                      {unifiedModules.length} {unifiedModules.length === 1 ? 'модуль' : unifiedModules.length >= 2 && unifiedModules.length <= 4 ? 'модуля' : 'модулей'}
                    </p>
                  </div>
                </div>
                <div className="flex gap-2">
                  <Button
                    size="sm"
                    onClick={() => {
                      resetLearningModuleForm();
                      setShowModuleForm('learning');
                    }}
                  >
                    <IconPlus className="w-4 h-4" />
                    Учебный
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => {
                      resetTestModuleForm();
                      setShowModuleForm('test');
                    }}
                    className="border-emerald-300 text-emerald-700 hover:bg-emerald-50"
                  >
                    <IconTestPipe className="w-4 h-4" />
                    Тестовый
                  </Button>
                </div>
              </div>

              {isLoadingModules ? (
                <div className="text-center py-12">
                  <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-indigo-600"></div>
                </div>
              ) : unifiedModules.length === 0 ? (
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
                  {unifiedModules.map((module, index) => (
                    <div
                      key={module.id}
                      className={`group flex items-center justify-between p-4 bg-white rounded-xl border border-gray-200 hover:shadow-md transition-all ${
                        module.type === 'learning' 
                          ? 'hover:border-indigo-300' 
                          : 'hover:border-emerald-300'
                      }`}
                    >
                      <div className="flex items-center gap-4">
                        <div className={`inline-flex items-center justify-center w-8 h-8 rounded-lg text-sm font-bold ${
                          module.type === 'learning'
                            ? 'bg-indigo-100 text-indigo-600'
                            : 'bg-emerald-100 text-emerald-600'
                        }`}>
                          {index + 1}
                        </div>
                        <div className={`inline-flex items-center justify-center w-8 h-8 rounded-lg ${
                          module.type === 'learning'
                            ? 'bg-indigo-50'
                            : 'bg-emerald-50'
                        }`}>
                          {module.type === 'learning' ? (
                            <IconBook className="w-4 h-4 text-indigo-600" />
                          ) : (
                            <IconTestPipe className="w-4 h-4 text-emerald-600" />
                          )}
                        </div>
                        <div>
                          <h4 className="font-medium text-gray-900">{module.name}</h4>
                          <p className="text-sm text-gray-500">
                            {module.type === 'learning' ? (
                              <>{module.lessonsCount} уроков</>
                            ) : (
                              <>{module.questionsCount} вопросов | Макс. попыток: {module.maxAttempts}</>
                            )}
                          </p>
                        </div>
                      </div>
                      <div className="flex items-center gap-2 opacity-0 group-hover:opacity-100 transition-opacity">
                        <Link
                          to={
                            module.type === 'learning'
                              ? routes.learningModuleEdit(courseId!, module.id)
                              : routes.testModuleEdit(courseId!, module.id)
                          }
                          className={`p-2 rounded-lg transition-colors ${
                            module.type === 'learning'
                              ? 'text-gray-400 hover:text-indigo-600 hover:bg-indigo-50'
                              : 'text-gray-400 hover:text-emerald-600 hover:bg-emerald-50'
                          }`}
                        >
                          <IconEdit className="w-4 h-4" />
                        </Link>
                        <button
                          onClick={() => 
                            module.type === 'learning' 
                              ? handleDeleteLearningModule(module.id)
                              : handleDeleteTestModule(module.id)
                          }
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
          {showModuleForm === 'learning' && (
            <div className="lg:col-span-1">
              <Card className="sticky top-24">
                <h3 className="text-lg font-bold text-gray-900 mb-4">
                  Новый учебный модуль
                </h3>

                <form onSubmit={handleCreateLearningModule} className="space-y-4">
                  <Input
                    label="Название модуля"
                    value={moduleFormData.name}
                    onChange={(e) =>
                      setModuleFormData((prev) => ({ ...prev, name: e.target.value }))
                    }
                    placeholder="Введение в тему"
                    required
                  />

                  <div className="flex gap-2 pt-4">
                    <Button type="submit" fullWidth>
                      Создать
                    </Button>
                    <Button
                      type="button"
                      variant="outline"
                      onClick={resetLearningModuleForm}
                      fullWidth
                    >
                      Отмена
                    </Button>
                  </div>
                </form>
              </Card>
            </div>
          )}

          {showModuleForm === 'test' && (
            <div className="lg:col-span-1">
              <Card className="sticky top-24">
                <h3 className="text-lg font-bold text-gray-900 mb-4">
                  Новый тестовый модуль
                </h3>

                <form onSubmit={handleCreateTestModule} className="space-y-4">
                  <Input
                    label="Название модуля"
                    value={testModuleFormData.name}
                    onChange={(e) =>
                      setTestModuleFormData((prev) => ({ ...prev, name: e.target.value }))
                    }
                    placeholder="Проверка знаний"
                    required
                  />

                  <Input
                    label="Максимальное количество попыток"
                    type="number"
                    value={testModuleFormData.maxAttempts}
                    onChange={(e) =>
                      setTestModuleFormData((prev) => ({ ...prev, maxAttempts: e.target.value }))
                    }
                    placeholder="3"
                    min="1"
                    required
                  />

                  <div className="flex gap-2 pt-4">
                    <Button type="submit" fullWidth variant="outline" className="border-emerald-300 text-emerald-700 hover:bg-emerald-50">
                      Создать
                    </Button>
                    <Button
                      type="button"
                      variant="outline"
                      onClick={resetTestModuleForm}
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

      <ConfirmDialog />
    </div>
  );
};
