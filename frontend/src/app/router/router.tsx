import { createBrowserRouter } from 'react-router-dom';
import { CoursesPage, CourseDetailPage, LoginPage, RegisterPage } from '../pages';
import { ProfilePage } from '../pages/profile-page';
import { CourseForm } from '../pages/course-edit-page';
import { CourseManagePage } from '../pages/course-manage-page';

export const router = createBrowserRouter([
  {
    path: '/',
    element: <CoursesPage />,
  },
  {
    path: '/courses',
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
  {
    path: '/profile',
    element: <ProfilePage />,
  },
  {
    path: '/profile/courses/new',
    element: <CourseForm />,
  },
  {
    path: '/profile/courses/:courseId',
    element: <CourseManagePage />,
  },
]);
