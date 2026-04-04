import { createBrowserRouter } from "react-router-dom";
import {
  CoursesPage,
  CourseDetailPage,
  LoginPage,
  RegisterPage,
} from "../pages";
import { ProfilePage } from "../pages/profile-page";
import { CourseForm } from "../pages/course-edit-page";
import { CourseManagePage } from "../pages/course-manage-page";
import { TestModuleEditPage } from "../pages/test-module-edit-page";
import { TestModuleGradingPage } from "../pages";
import { LearningModuleEditPage } from "../pages/learning-module-edit-page";
import { LearningModulePage } from "../pages/learning-module-page/LearningModulePage";
import { TestModulePage } from "../pages/test-module-page/TestModulePage";
import { VerificationSessionPage } from "../pages/test-module-grading-page/VerificationSessionPage";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <CoursesPage />,
  },
  {
    path: "/courses",
    element: <CoursesPage />,
  },
  {
    path: "/courses/:id",
    element: <CourseDetailPage />,
  },
  {
    path: "/courses/:courseId/learning-modules/:moduleId",
    element: <LearningModulePage />,
  },
  {
    path: "/courses/:courseId/test-modules/:moduleId",
    element: <TestModulePage />,
  },
  {
    path: "/login",
    element: <LoginPage />,
  },
  {
    path: "/register",
    element: <RegisterPage />,
  },
  {
    path: "/profile",
    element: <ProfilePage />,
  },
  {
    path: "/profile/courses/new",
    element: <CourseForm />,
  },
  {
    path: "/profile/courses/:courseId",
    element: <CourseManagePage />,
  },
  {
    path: "/profile/courses/:courseId/test-modules/:moduleId/edit",
    element: <TestModuleEditPage />,
  },
  {
    path: "/profile/courses/:courseId/test-modules/:moduleId/grading/:questionId?",
    element: <TestModuleGradingPage />,
  },
  {
    path: "/profile/courses/:courseId/test-modules/:moduleId/grading/:questionId/session/:sessionId",
    element: <VerificationSessionPage />,
  },
  {
    path: "/profile/courses/:courseId/learning-modules/:moduleId/edit",
    element: <LearningModuleEditPage />,
  },
]);
