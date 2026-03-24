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
  modules: ModuleBase[];
}

export interface ModuleBase {
  id: string;
  name: string;
  moduleOrderNumber: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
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
}

// Параметры для запроса курсов
export interface GetCoursesParams {
  page?: number;
  pageSize?: number;
  search?: string;
}
