import { useParams } from 'react-router-dom';
import { useEffect, useState } from 'react';
import { coursesService } from '../../../shared/api/services';
import type { Course } from '../../../shared/types';
import { IconArrowLeft, IconBook, IconLayoutDashboard } from '@tabler/icons-react';
import { Link } from 'react-router-dom';

export function CourseDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [course, setCourse] = useState<Course | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;

    coursesService
      .getCourseById(id)
      .then(setCourse)
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50 flex items-center justify-center">
        <div className="relative">
          <div className="w-16 h-16 border-4 border-blue-200 border-t-blue-600 rounded-full animate-spin"></div>
        </div>
      </div>
    );
  }

  if (error || !course) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50 flex items-center justify-center px-4">
        <div className="text-center max-w-md">
          <div className="inline-flex items-center justify-center w-20 h-20 bg-red-100 rounded-full mb-6">
            <svg className="w-10 h-10 text-red-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
          </div>
          <p className="text-red-600 font-medium text-lg mb-2">Курс не найден</p>
          <p className="text-gray-500 mb-6">{error || 'Запрошенный курс не существует'}</p>
          <Link
            to="/"
            className="inline-flex items-center gap-2 px-6 py-3 bg-gradient-to-r from-blue-600 to-indigo-600 
                     text-white font-medium rounded-xl hover:from-blue-700 hover:to-indigo-700 
                     transition-all shadow-lg hover:shadow-xl"
          >
            <IconArrowLeft className="w-5 h-5" />
            Вернуться к каталогу
          </Link>
        </div>
      </div>
    );
  }

  const modulesCount = course.modules?.length || 0;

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
                  {course.name}
                </h1>
                <div className="flex items-center gap-4 text-sm text-gray-500">
                  <span className="inline-flex items-center gap-1.5 px-3 py-1 bg-blue-100 text-blue-700 rounded-full font-medium">
                    <IconBook className="w-4 h-4" />
                    {modulesCount} {modulesCount === 1 ? 'модуль' : modulesCount >= 2 && modulesCount <= 4 ? 'модуля' : 'модулей'}
                  </span>
                </div>
              </div>
            </div>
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
            {course.description}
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

          {modulesCount > 0 ? (
            <div className="space-y-3">
              {course.modules.map((module) => (
                <div
                  key={module.id}
                  className="group p-5 bg-gradient-to-r from-gray-50 to-white rounded-xl border border-gray-100
                           hover:border-blue-200 hover:shadow-md transition-all duration-200"
                >
                  <div className="flex items-center gap-4">
                    <div className="flex-shrink-0 w-10 h-10 bg-gradient-to-br from-blue-500 to-indigo-500 
                                  rounded-lg flex items-center justify-center text-white font-bold text-sm">
                      {module.moduleOrderNumber}
                    </div>
                    <div className="flex-1">
                      <h4 className="font-semibold text-gray-900 group-hover:text-blue-600 transition-colors">
                        {module.name}
                      </h4>
                      <p className="text-sm text-gray-500">
                        {module.isActive ? 'Активен' : 'Неактивен'}
                      </p>
                    </div>
                    <IconArrowLeft className="w-5 h-5 text-gray-300 group-hover:text-blue-500 transition-colors rotate-180" />
                  </div>
                </div>
              ))}
            </div>
          ) : (
            <div className="text-center py-12">
              <div className="inline-flex items-center justify-center w-16 h-16 bg-gray-100 rounded-full mb-4">
                <IconLayoutDashboard className="w-8 h-8 text-gray-400" />
              </div>
              <p className="text-gray-600 font-medium mb-1">Модулей пока нет</p>
              <p className="text-gray-500 text-sm">Контент курса находится в разработке</p>
            </div>
          )}
        </div>
      </main>
    </div>
  );
}
