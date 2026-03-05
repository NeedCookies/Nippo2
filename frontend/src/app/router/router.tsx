import { createBrowserRouter } from 'react-router-dom';
import { CoursesPage, CourseDetailPage, LoginPage, RegisterPage } from '../pages';

export const router = createBrowserRouter([
  {
    path: '/',
    element: <CoursesPage />,
  },
  {
    path: '/courses/:id',
    element: <CourseDetailPage />,
  },
  {
    path: '/login',
    element: <LoginPage />,
  },
  {
    path: '/register',
    element: <RegisterPage />,
  },
]);
