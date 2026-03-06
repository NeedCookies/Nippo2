import { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { useProfileStore } from '../../store/profile.store';
import { Button } from '../../../shared/ui/Button';
import { Input } from '../../../shared/ui/Input';
import { Card } from '../../../shared/ui/Card';
import { ErrorMessage } from '../../../shared/ui/ErrorMessage';
import { IconBook, IconArrowLeft } from '@tabler/icons-react';

export const CourseForm = () => {
  const navigate = useNavigate();
  const { courseId } = useParams<{ courseId: string }>();
  const isEditMode = !!courseId;

  const {
    authorCourses,
    fetchAuthorCourses,
    createCourse,
    updateCourse,
    isLoading,
    error,
    clearError,
  } = useProfileStore();

  const [formData, setFormData] = useState({
    name: '',
    description: '',
  });

  const existingCourse = authorCourses.find((c) => c.id === courseId);

  useEffect(() => {
    fetchAuthorCourses();
  }, [fetchAuthorCourses]);

  useEffect(() => {
    if (existingCourse && isEditMode) {
      setFormData({
        name: existingCourse.name,
        description: existingCourse.description,
      });
    }
  }, [existingCourse, isEditMode]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    clearError();
    try {
      if (isEditMode && courseId) {
        await updateCourse(courseId, formData);
      } else {
        const newCourse = await createCourse(formData);
        navigate(`/profile/courses/${newCourse.id}`);
        return;
      }
      navigate('/profile');
    } catch {
      // Ошибка уже обработана в store
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    setFormData((prev) => ({
      ...prev,
      [e.target.name]: e.target.value,
    }));
  };

  const handleCancel = () => {
    navigate('/profile');
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200">
        <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-6">
            <button
              onClick={handleCancel}
              className="inline-flex items-center gap-2 text-gray-600 hover:text-gray-900 font-medium transition-colors mb-4"
            >
              <IconArrowLeft className="w-4 h-4" />
              Назад к профилю
            </button>

            <div className="flex items-center gap-3">
              <div className="inline-flex items-center justify-center w-10 h-10 bg-gradient-to-br from-blue-500 to-indigo-500 rounded-lg shadow-md">
                <IconBook className="w-5 h-5 text-white" />
              </div>
              <div>
                <h2 className="text-2xl font-bold text-gray-900">
                  {isEditMode ? 'Редактировать курс' : 'Создать новый курс'}
                </h2>
                <p className="text-sm text-gray-500">
                  {isEditMode ? 'Внесите изменения в курс' : 'Заполните информацию о курсе'}
                </p>
              </div>
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <Card className="max-w-3xl">
          {error && <ErrorMessage message={error} />}

          <form className="mt-8 space-y-6" onSubmit={handleSubmit}>
            <div className="space-y-4">
              <Input
                name="name"
                label="Название курса"
                value={formData.name}
                onChange={handleChange}
                placeholder="Введение в программирование"
                required
              />

              <div>
                <label
                  htmlFor="description"
                  className="block text-sm font-medium text-gray-700 mb-1"
                >
                  Описание курса
                </label>
                <textarea
                  id="description"
                  name="description"
                  value={formData.description}
                  onChange={handleChange}
                  placeholder="Опишите, чему научатся студенты после прохождения этого курса..."
                  rows={6}
                  required
                  className="appearance-none relative block w-full px-4 py-3 border border-gray-300 placeholder-gray-500 text-gray-900 rounded-lg focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 focus:z-10 sm:text-sm transition-all bg-white/50 backdrop-blur-sm"
                />
              </div>
            </div>

            <div className="flex gap-3 pt-4">
              <Button type="submit" isLoading={isLoading} fullWidth>
                {isEditMode ? 'Сохранить изменения' : 'Создать курс'}
              </Button>
              <Button
                type="button"
                variant="outline"
                onClick={handleCancel}
                fullWidth
              >
                Отмена
              </Button>
            </div>
          </form>
        </Card>
      </main>
    </div>
  );
};
