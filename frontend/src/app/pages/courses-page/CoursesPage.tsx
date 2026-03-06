import { useEffect, useCallback } from 'react';
import { Link } from 'react-router-dom';
import { useCoursesStore } from '../../store/courses.store';
import { useAuthStore } from '../../store/auth.store';
import { CourseGrid } from '../../../widgets/course-grid';
import { SearchBar } from '../../../widgets/search-bar';
import { Button } from '../../../shared/ui/Button';
import { IconBook, IconSchool, IconUser } from '@tabler/icons-react';

export function CoursesPage() {
  const { courses, isLoading, error, fetchCourses, setSearchQuery } = useCoursesStore();
  const { user, logout } = useAuthStore();

  useEffect(() => {
    fetchCourses();
  }, [fetchCourses]);

  const handleSearch = useCallback((query: string) => {
    setSearchQuery(query);
    fetchCourses({ search: query, page: 1 });
  }, [fetchCourses, setSearchQuery]);

  const isAuthenticated = !!user;

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200 sticky top-0 z-10">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-6">
            {/* Logo and Nav */}
            <div className="flex items-center justify-between mb-6">
              <Link to="/" className="flex items-center gap-3">
                <div className="inline-flex items-center justify-center w-12 h-12 bg-gradient-to-br from-blue-600 to-indigo-600 rounded-xl shadow-lg">
                  <IconSchool className="w-6 h-6 text-white" />
                </div>
                <div>
                  <h1 className="text-xl font-bold text-gray-900">Nippo2</h1>
                  <p className="text-xs text-gray-500">Платформа обучения</p>
                </div>
              </Link>
              <div className="flex items-center gap-4">
                {isAuthenticated ? (
                  <>
                    <Link
                      to="/profile"
                      className="inline-flex items-center gap-2 text-gray-600 hover:text-gray-900 font-medium transition-colors"
                    >
                      <IconUser className="w-4 h-4" />
                      Профиль
                    </Link>
                    <Button variant="outline" size="sm" onClick={logout}>
                      Выйти
                    </Button>
                  </>
                ) : (
                  <>
                    <Link
                      to="/login"
                      className="text-gray-600 hover:text-gray-900 font-medium transition-colors"
                    >
                      Войти
                    </Link>
                    <Link
                      to="/register"
                      className="px-4 py-2 bg-gradient-to-r from-blue-600 to-indigo-600 text-white font-medium rounded-lg
                               hover:from-blue-700 hover:to-indigo-700 transition-all shadow-md hover:shadow-lg"
                    >
                      Регистрация
                    </Link>
                  </>
                )}
              </div>
            </div>

            {/* Title and Search */}
            <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
              <div>
                <h2 className="text-3xl font-bold text-gray-900 flex items-center gap-3">
                  <IconBook className="w-8 h-8 text-blue-600" />
                  Каталог курсов
                </h2>
                <p className="text-gray-500 mt-1">
                  Найдите идеальный курс для развития ваших навыков
                </p>
              </div>
              <div className="w-full sm:w-80">
                <SearchBar
                  onSearch={handleSearch}
                  placeholder="Поиск курсов..."
                />
              </div>
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Stats */}
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 mb-8">
          <div className="bg-white rounded-xl p-4 shadow-sm border border-gray-100">
            <div className="text-2xl font-bold text-blue-600">
              {courses.length}
            </div>
            <div className="text-sm text-gray-500">Доступных курсов</div>
          </div>
          <div className="bg-white rounded-xl p-4 shadow-sm border border-gray-100">
            <div className="text-2xl font-bold text-indigo-600">
              {courses.reduce((acc, c) => acc + (c.modules?.length || 0), 0)}
            </div>
            <div className="text-sm text-gray-500">Модулей</div>
          </div>
          <div className="bg-white rounded-xl p-4 shadow-sm border border-gray-100">
            <div className="text-2xl font-bold text-purple-600">∞</div>
            <div className="text-sm text-gray-500">Возможностей</div>
          </div>
        </div>

        {/* Course Grid */}
        <CourseGrid courses={courses} loading={isLoading} error={error} />
      </main>

      {/* Footer */}
      <footer className="bg-white border-t border-gray-200 mt-16">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div className="flex items-center gap-2 text-gray-600">
              <IconSchool className="w-5 h-5" />
              <span className="font-medium">Nippo2</span>
            </div>
            <p className="text-sm text-gray-500">
              © 2026 Платформа обучения. Все права защищены.
            </p>
          </div>
        </div>
      </footer>
    </div>
  );
}
