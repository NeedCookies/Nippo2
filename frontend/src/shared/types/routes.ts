export const AppRoutes = {
  HOME: "/",
  COURSES: "/courses",
  COURSE_DETAIL: "/courses/:courseId",
  LEARNING_MODULE: "/courses/:courseId/learning-modules/:moduleId",
  TEST_MODULE: "/courses/:courseId/test-modules/:moduleId",
  LOGIN: "/login",
  REGISTER: "/register",
  PROFILE: "/profile",
  PROFILE_COURSE_NEW: "/profile/courses/new",
  PROFILE_COURSE: "/profile/courses/:courseId",
  TEST_MODULE_EDIT: "/profile/courses/:courseId/test-modules/:moduleId/edit",
  TEST_MODULE_GRADING:
    "/profile/courses/:courseId/test-modules/:moduleId/grading/:questionId?",
  VERIFICATION_SESSION:
    "/profile/courses/:courseId/test-modules/:moduleId/grading/:questionId/session/:sessionId",
  LEARNING_MODULE_EDIT:
    "/profile/courses/:courseId/learning-modules/:moduleId/edit",
} as const;

export const routes = {
  home: () => AppRoutes.HOME,
  courses: () => AppRoutes.COURSES,
  courseDetail: (courseId: string) => `/courses/${courseId}`,
  learningModule: (courseId: string, moduleId: string) =>
    `/courses/${courseId}/learning-modules/${moduleId}`,
  testModule: (courseId: string, moduleId: string) =>
    `/courses/${courseId}/test-modules/${moduleId}`,
  login: () => AppRoutes.LOGIN,
  register: () => AppRoutes.REGISTER,
  profile: () => AppRoutes.PROFILE,
  profileCourseNew: () => AppRoutes.PROFILE_COURSE_NEW,
  profileCourse: (courseId: string) => `/profile/courses/${courseId}`,
  testModuleEdit: (courseId: string, moduleId: string) =>
    `/profile/courses/${courseId}/test-modules/${moduleId}/edit`,
  testModuleGrading: (
    courseId: string,
    moduleId: string,
    questionId?: string,
  ) => {
    const base = `/profile/courses/${courseId}/test-modules/${moduleId}/grading`;
    return questionId ? `${base}/${questionId}` : base;
  },
  verificationSession: (
    courseId: string,
    moduleId: string,
    questionId: string,
    sessionId: string,
  ) =>
    `/profile/courses/${courseId}/test-modules/${moduleId}/grading/${questionId}/session/${sessionId}`,
  learningModuleEdit: (courseId: string, moduleId: string) =>
    `/profile/courses/${courseId}/learning-modules/${moduleId}/edit`,
} as const;
