import { useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useProfileStore } from '../../store/profile.store';
import { useAuthStore } from '../../store/auth.store';
import { useEnrollmentsStore } from '../../store/enrollments.store';
import { ProfileForm } from './ProfileForm';
import { Button } from '../../../shared/ui/Button';
import { routes } from '../../../shared/types/routes';
import { IconSchool, IconBook, IconPlus, IconArrowRight, IconClock, IconCheck } from '@tabler/icons-react';

export const ProfilePage = () => {
  const { profile, fetchProfile, authorCourses, fetchAuthorCourses } = useProfileStore();
  const { logout, user } = useAuthStore();
  const { enrollments, fetchMyEnrollments } = useEnrollmentsStore();

  useEffect(() => {
    fetchProfile();
    if (user?.role === 'Author' || user?.role === 'Admin') {
      fetchAuthorCourses();
    }
    fetchMyEnrollments();
  }, [fetchProfile, fetchAuthorCourses, fetchMyEnrollments, user?.role]);

  const handleLogout = () => {
    logout();
  };

  const authorCoursesCount = authorCourses.length;
  const enrolledCoursesCount = enrollments.length;

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
      {/* Header */}
      <header className="bg-white/80 backdrop-blur-md border-b border-gray-200 sticky top-0 z-10">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="py-6">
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
                <Link
                  to="/courses"
                  className="text-gray-600 hover:text-gray-900 font-medium transition-colors"
                >
                  Курсы
                </Link>
                <Button variant="outline" size="sm" onClick={handleLogout}>
                  Выйти
                </Button>
              </div>
            </div>

            {/* Page Title */}
            <div className="flex items-center gap-3">
              <div className="inline-flex items-center justify-center w-10 h-10 bg-gradient-to-br from-indigo-500 to-purple-500 rounded-lg shadow-md">
                <IconBook className="w-5 h-5 text-white" />
              </div>
              <div>
                <h2 className="text-2xl font-bold text-gray-900">Личный кабинет</h2>
                <p className="text-sm text-gray-500">
                  {profile ? `${profile.firstName} ${profile.lastName}` : 'Загрузка...'}
                </p>
              </div>
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Left Column - Profile Info */}
          <div className="lg:col-span-1">
            <ProfileForm />
          </div>

          {/* Right Column - Courses */}
          <div className="lg:col-span-2 space-y-8">
            {/* Enrolled Courses Section */}
            {enrolledCoursesCount > 0 && (
              <div className="bg-white/80 backdrop-blur-lg rounded-2xl shadow-xl border border-white/20 p-8">
                <div className="flex items-center justify-between mb-6">
                  <div className="flex items-center gap-3">
                    <div className="inline-flex items-center justify-center w-10 h-10 bg-gradient-to-br from-green-500 to-emerald-500 rounded-lg shadow-md">
                      <IconCheck className="w-5 h-5 text-white" />
                    </div>
                    <div>
                      <h3 className="text-xl font-bold text-gray-900">Мои записи</h3>
                      <p className="text-sm text-gray-500">
                        {enrolledCoursesCount} {enrolledCoursesCount === 1 ? 'курс' : enrolledCoursesCount >= 2 && enrolledCoursesCount <= 4 ? 'курса' : 'курсов'}
                      </p>
                    </div>
                  </div>
                  <Link
                    to="/courses"
                    className="inline-flex items-center gap-2 px-4 py-2 bg-gradient-to-r from-green-600 to-emerald-600 text-white font-medium rounded-lg
                             hover:from-green-700 hover:to-emerald-700 transition-all shadow-md hover:shadow-lg"
                  >
                    <IconPlus className="w-4 h-4" />
                    Записаться
                  </Link>
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  {enrollments.map((enrollment) => (
                    <Link
                      key={enrollment.id}
                      to={routes.courseDetail(enrollment.courseId)}
                      className="group block bg-white rounded-xl shadow-sm hover:shadow-xl transition-all duration-300 overflow-hidden
                               border border-gray-100 hover:border-green-200 transform hover:-translate-y-1"
                    >
                      <div className="h-20 bg-gradient-to-br from-green-500 via-emerald-500 to-teal-500 relative overflow-hidden">
                        <div className="absolute inset-0 bg-black/10"></div>
                        <div className="absolute bottom-3 left-3 right-3">
                          <div className="flex items-center justify-between">
                            <div className="flex items-center gap-2 text-white/90 text-xs">
                              <IconBook className="w-3 h-3" />
                              <span>{enrollment.totalLessonsCount} уроков</span>
                            </div>
                            <div className="flex items-center gap-1 text-white/90 text-xs">
                              <IconCheck className="w-3 h-3" />
                              <span>{enrollment.completedLessonsCount} пройдено</span>
                            </div>
                          </div>
                          {/* Progress bar */}
                          <div className="mt-2 w-full bg-white/20 rounded-full h-1.5">
                            <div 
                              className="bg-white h-1.5 rounded-full transition-all"
                              style={{ 
                                width: enrollment.totalLessonsCount > 0 
                                  ? `${(enrollment.completedLessonsCount / enrollment.totalLessonsCount) * 100}%` 
                                  : '0%' 
                              }}
                            ></div>
                          </div>
                        </div>
                      </div>
                      <div className="p-4">
                        <h4 className="text-base font-bold text-gray-900 mb-2 line-clamp-2 group-hover:text-green-600 transition-colors">
                          {enrollment.courseName}
                        </h4>
                        <div className="flex items-center gap-2 text-xs text-gray-500 mb-3">
                          <IconClock className="w-3 h-3" />
                          <span>Записан {new Date(enrollment.enrolledAt).toLocaleDateString('ru-RU')}</span>
                        </div>
                        <div className="flex items-center justify-between pt-3 border-t border-gray-100">
                          <span className="text-xs font-medium text-gray-400 uppercase tracking-wide">
                            Обучение
                          </span>
                          <span className="inline-flex items-center gap-1 text-sm font-medium text-green-600 group-hover:gap-2 transition-all">
                            Продолжить
                            <IconArrowRight className="w-3 h-3" />
                          </span>
                        </div>
                      </div>
                    </Link>
                  ))}
                </div>
              </div>
            )}

            {/* Author Courses Section */}
            {(user?.role === 'Author' || user?.role === 'Admin') && (
              <div className="bg-white/80 backdrop-blur-lg rounded-2xl shadow-xl border border-white/20 p-8">
                <div className="flex items-center justify-between mb-6">
                  <div className="flex items-center gap-3">
                    <div className="inline-flex items-center justify-center w-10 h-10 bg-gradient-to-br from-blue-500 to-indigo-500 rounded-lg shadow-md">
                      <IconBook className="w-5 h-5 text-white" />
                    </div>
                    <div>
                      <h3 className="text-xl font-bold text-gray-900">Мои курсы</h3>
                      <p className="text-sm text-gray-500">
                        {authorCoursesCount} {authorCoursesCount === 1 ? 'курс' : authorCoursesCount >= 2 && authorCoursesCount <= 4 ? 'курса' : 'курсов'}
                      </p>
                    </div>
                  </div>
                  <Link
                    to="/profile/courses/new"
                    className="inline-flex items-center gap-2 px-4 py-2 bg-gradient-to-r from-blue-600 to-indigo-600 text-white font-medium rounded-lg
                             hover:from-blue-700 hover:to-indigo-700 transition-all shadow-md hover:shadow-lg"
                  >
                    <IconPlus className="w-4 h-4" />
                    Создать курс
                  </Link>
                </div>

                {authorCourses.length === 0 ? (
                  <div className="text-center py-12">
                    <div className="inline-flex items-center justify-center w-16 h-16 bg-gray-100 rounded-full mb-4">
                      <IconBook className="w-8 h-8 text-gray-400" />
                    </div>
                    <h4 className="text-lg font-medium text-gray-900 mb-2">
                      У вас пока нет курсов
                    </h4>
                    <p className="text-gray-500 mb-6">
                      Создайте свой первый курс и начните обучать студентов
                    </p>
                    <Link
                      to="/profile/courses/new"
                      className="inline-flex items-center gap-2 px-6 py-3 bg-gradient-to-r from-blue-600 to-indigo-600 text-white font-medium rounded-lg
                               hover:from-blue-700 hover:to-indigo-700 transition-all shadow-md hover:shadow-lg"
                    >
                      <IconPlus className="w-4 h-4" />
                      Создать курс
                    </Link>
                  </div>
                ) : (
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    {authorCourses.map((course) => (
                      <Link
                        key={course.id}
                        to={routes.profileCourse(course.id)}
                        className="group block bg-white rounded-xl shadow-sm hover:shadow-xl transition-all duration-300 overflow-hidden
                                 border border-gray-100 hover:border-blue-200 transform hover:-translate-y-1"
                      >
                        <div className="h-20 bg-gradient-to-br from-blue-500 via-indigo-500 to-purple-500 relative overflow-hidden">
                          <div className="absolute inset-0 bg-black/10"></div>
                          <div className="absolute bottom-3 left-3 right-3">
                            <div className="flex items-center gap-2 text-white/90 text-xs">
                              <IconBook className="w-3 h-3" />
                              <span>{course.modules?.length || 0} {course.modules?.length === 1 ? 'модуль' : course.modules?.length >= 2 && course.modules?.length <= 4 ? 'модуля' : 'модулей'}</span>
                            </div>
                          </div>
                        </div>
                        <div className="p-4">
                          <h4 className="text-base font-bold text-gray-900 mb-2 line-clamp-2 group-hover:text-blue-600 transition-colors">
                            {course.name}
                          </h4>
                          <p className="text-gray-500 text-sm line-clamp-2 mb-3">
                            {course.description}
                          </p>
                          <div className="flex items-center justify-between pt-3 border-t border-gray-100">
                            <span className="text-xs font-medium text-gray-400 uppercase tracking-wide">
                              Курс
                            </span>
                            <span className="inline-flex items-center gap-1 text-sm font-medium text-blue-600 group-hover:gap-2 transition-all">
                              Редактировать
                              <IconArrowRight className="w-3 h-3" />
                            </span>
                          </div>
                        </div>
                      </Link>
                    ))}
                  </div>
                )}
              </div>
            )}

            {/* Empty state - no enrolled courses */}
            {enrolledCoursesCount === 0 && (user?.role === 'Author' || user?.role === 'Admin') && (
              <div className="bg-white/80 backdrop-blur-lg rounded-2xl shadow-xl border border-white/20 p-8">
                <div className="flex items-center gap-3 mb-4">
                  <div className="inline-flex items-center justify-center w-10 h-10 bg-gradient-to-br from-green-500 to-emerald-500 rounded-lg shadow-md">
                    <IconCheck className="w-5 h-5 text-white" />
                  </div>
                  <div>
                    <h3 className="text-xl font-bold text-gray-900">Мои записи</h3>
                    <p className="text-sm text-gray-500">Вы пока не записаны ни на один курс</p>
                  </div>
                </div>
                <Link
                  to="/courses"
                  className="inline-flex items-center gap-2 px-6 py-3 bg-gradient-to-r from-green-600 to-emerald-600 text-white font-medium rounded-lg
                           hover:from-green-700 hover:to-emerald-700 transition-all shadow-md hover:shadow-lg"
                >
                  <IconPlus className="w-4 h-4" />
                  Выбрать курс для обучения
                </Link>
              </div>
            )}
          </div>
        </div>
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
};
