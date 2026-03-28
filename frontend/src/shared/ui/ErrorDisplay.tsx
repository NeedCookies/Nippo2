import { Link } from 'react-router-dom';

interface ErrorDisplayProps {
  title?: string;
  message?: string;
  showBackButton?: boolean;
  backLink?: string;
  backText?: string;
  onRetry?: () => void;
}

export function ErrorDisplay({
  title = 'Что-то пошло не так',
  message,
  showBackButton = true,
  backLink = '/',
  backText = 'Назад',
}: ErrorDisplayProps) {
  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50 flex items-center justify-center px-4">
      <div className="text-center max-w-md">
        <div className="inline-flex items-center justify-center w-20 h-20 bg-red-100 rounded-full mb-6">
          <svg className="w-10 h-10 text-red-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
          </svg>
        </div>
        <p className="text-red-600 font-medium text-lg mb-2">{title}</p>
        {message && <p className="text-gray-500 mb-6">{message}</p>}
        {showBackButton && (
          <Link
            to={backLink}
            className="inline-flex items-center gap-2 px-6 py-3 bg-gradient-to-r from-blue-600 to-indigo-600 
                     text-white font-medium rounded-xl hover:from-blue-700 hover:to-indigo-700 
                     transition-all shadow-lg hover:shadow-xl"
          >
            <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M10 19l-7-7m0 0l7-7m-7 7h18" />
            </svg>
            {backText}
          </Link>
        )}
      </div>
    </div>
  );
}

interface NotFoundDisplayProps {
  title?: string;
  message?: string;
  showBackButton?: boolean;
  backLink?: string;
  backText?: string;
}

export function NotFoundDisplay({
  title = 'Не найдено',
  message,
  showBackButton = true,
  backLink = '/',
  backText = 'На главную',
}: NotFoundDisplayProps) {
  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50 flex items-center justify-center px-4">
      <div className="text-center max-w-md">
        <div className="inline-flex items-center justify-center w-20 h-20 bg-gray-100 rounded-full mb-6">
          <svg className="w-10 h-10 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9.172 16.172a4 4 0 015.656 0M9 10h.01M15 10h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
          </svg>
        </div>
        <p className="text-gray-900 font-medium text-lg mb-2">{title}</p>
        {message && <p className="text-gray-500 mb-6">{message}</p>}
        {showBackButton && (
          <Link
            to={backLink}
            className="inline-flex items-center gap-2 px-6 py-3 bg-gradient-to-r from-blue-600 to-indigo-600 
                     text-white font-medium rounded-xl hover:from-blue-700 hover:to-indigo-700 
                     transition-all shadow-lg hover:shadow-xl"
          >
            <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M10 19l-7-7m0 0l7-7m-7 7h18" />
            </svg>
            {backText}
          </Link>
        )}
      </div>
    </div>
  );
}
