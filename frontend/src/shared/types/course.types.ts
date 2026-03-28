// Базовые типы для сущностей курса
export interface Course {
  id: string;
  name: string;
  description: string;
  authorId?: string;
  createdAt: string;
  updatedAt: string;
  isActive: boolean;
  isPublished: boolean;
  modules: (ModuleBase | LearningModule | TestModule)[];
}

export interface ModuleBase {
  id: string;
  name: string;
  moduleOrderNumber: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

export function isLearningModule(module: ModuleBase | LearningModule | TestModule): module is LearningModule {
  return 'lessons' in module && Array.isArray((module as LearningModule).lessons);
}

export function isTestModule(module: ModuleBase | LearningModule | TestModule): module is TestModule {
  return 'maxAttempts' in module && 'questions' in module && Array.isArray((module as TestModule).questions);
}

/**
 * DTO для курса с уроками (используется для зарегистрированных пользователей)
 */
export interface CourseWithModulesDto {
  id: string;
  name: string;
  description: string;
  authorId: string;
  isActive: boolean;
  isPublished: boolean;
  learningModules: LearningModuleWithLessonsDto[];
  testModules: TestModuleWithQuestionsDto[];
  createdAt: string;
  updatedAt: string;
}

export interface LearningModuleWithLessonsDto {
  id: string;
  name: string;
  moduleOrderNumber: number;
  isActive: boolean;
  lessons: LessonDetailDto[];
}

export interface LessonDetailDto {
  id: string;
  name: string;
  text: string;
  imageUrls: readonly string[];
  videoUrls: readonly string[];
  orderNumber: number;
}

export interface TestModuleWithQuestionsDto {
  id: string;
  name: string;
  moduleOrderNumber: number;
  isActive: boolean;
  maxAttempts: number;
  questions: QuestionDetailDto[];
}

/**
 * Сводная информация о вопросе, которая не должна содержать ответа на него
 */
export interface QuestionDetailDto {
  id: string;
  questionText: string;
  orderNumber: number;
  isOpenEnded: boolean;
}

export interface LearningModule extends ModuleBase {
  lessons: Lesson[];
}

export interface TestModule extends ModuleBase {
  maxAttempts: number;
  questions: Question[];
}

export interface Lesson {
  id: string;
  name: string;
  text: string;
  imageUrls: string[];
  videoUrls: string[];
  orderNumber: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface Question {
  id: string;
  questionText: string;
  rightAnswer: string;
  orderNumber: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

// DTO для публичного доступа
export interface PublicLearningModuleDto {
  id: string;
  name: string;
  moduleOrderNumber: number;
  lessonsCount: number;
}

export interface PublicTestModuleDto {
  id: string;
  name: string;
  moduleOrderNumber: number;
  maxAttempts: number;
  questionsCount: number;
}

export interface PublicLessonPreviewDto {
  id: string;
  name: string;
  orderNumber: number;
  textPreview: string | null;
}

export interface PublicQuestionPreviewDto {
  id: string;
  questionText: string;
  orderNumber: number;
}

// DTO для полного доступа (авторизованные пользователи)
export interface LearningModuleDto {
  id: string;
  name: string;
  moduleOrderNumber: number;
  lessons: LessonDto[];
}

export interface TestModuleDto {
  id: string;
  name: string;
  moduleOrderNumber: number;
  maxAttempts: number;
  questions: QuestionDto[];
}

export interface LessonDto {
  id: string;
  name: string;
  text: string;
  imageUrls: readonly string[];
  videoUrls: readonly string[];
  orderNumber: number;
}

export interface QuestionDto {
  id: string;
  questionText: string;
  orderNumber: number;
  rightAnswer?: string;
  isOpenEnded: boolean;
}

// Параметры для запроса курсов
export interface GetCoursesParams {
  page?: number;
  pageSize?: number;
  search?: string;
}

// Типы для записи на курс
export interface EnrollmentResponse {
  id: string;
  courseId: string;
  courseName: string;
  enrolledAt: string;
  completedLessonsCount: number;
  totalLessonsCount: number;
  isActive: boolean;
}

export interface LessonProgressResponse {
  id: string;
  lessonId: string;
  isCompleted: boolean;
  completedAt: string | null;
}

export interface QuestionAnswerResponse {
  attemptId: string;
  questionId: string;
  userAnswer: string;
  isCorrect: boolean;
  remainingAttempts: number;
  isOpenEnded: boolean;
}
