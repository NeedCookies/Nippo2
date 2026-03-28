import { Link } from 'react-router-dom';
import type { Course } from '../../shared/types';
import { routes } from '../../shared/types/routes';
import { IconBook, IconArrowRight } from '@tabler/icons-react';

interface CourseCardProps {
  course: Course;
}

export function CourseCard({ course }: CourseCardProps) {
  const modulesCount = course.modules?.length || 0;

  return (
    <Link
      to={routes.courseDetail(course.id)}
      className="group block bg-white rounded-2xl shadow-sm hover:shadow-xl transition-all duration-300 overflow-hidden
               border border-gray-100 hover:border-blue-200 transform hover:-translate-y-1"
    >
      {/* Card Header with Gradient */}
      <div className="h-24 bg-gradient-to-br from-blue-500 via-indigo-500 to-purple-500 relative overflow-hidden">
        <div className="absolute inset-0 bg-black/10"></div>
        <div className="absolute bottom-4 left-4 right-4">
          <div className="flex items-center gap-2 text-white/90 text-sm">
            <IconBook className="w-4 h-4" />
            <span>{modulesCount} {modulesCount === 1 ? 'модуль' : modulesCount >= 2 && modulesCount <= 4 ? 'модуля' : 'модулей'}</span>
          </div>
        </div>
        {/* Decorative circles */}
        <div className="absolute -top-4 -right-4 w-20 h-20 bg-white/10 rounded-full"></div>
        <div className="absolute -bottom-8 -left-8 w-24 h-24 bg-white/10 rounded-full"></div>
      </div>

      {/* Card Body */}
      <div className="p-5">
        <h3 className="text-lg font-bold text-gray-900 mb-2 line-clamp-2 group-hover:text-blue-600 transition-colors">
          {course.name}
        </h3>
        <p className="text-gray-500 text-sm line-clamp-3 mb-4 leading-relaxed">
          {course.description}
        </p>

        {/* Card Footer */}
        <div className="flex items-center justify-between pt-4 border-t border-gray-100">
          <span className="text-xs font-medium text-gray-400 uppercase tracking-wide">
            Курс
          </span>
          <span className="inline-flex items-center gap-1 text-sm font-medium text-blue-600 group-hover:gap-2 transition-all">
            Подробнее
            <IconArrowRight className="w-4 h-4" />
          </span>
        </div>
      </div>
    </Link>
  );
}
