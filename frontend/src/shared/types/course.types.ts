// Базовые типы для сущностей курса
export interface Course {
  id: string;
  name: string;
  description: string;
  authorId?: string;
  createdAt: string;
  updatedAt: string;
  isActive: boolean;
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
}

// Параметры для запроса курсов
export interface GetCoursesParams {
  page?: number;
  pageSize?: number;
  search?: string;
}

// DTO для создания и обновления
export interface CreateCourseRequest {
  name: string;
  description: string;
}

export interface UpdateCourseRequest {
  name?: string;
  description?: string;
  isActive?: boolean;
}

export interface CreateLearningModuleRequest {
  name: string;
  moduleOrderNumber: number;
}

export interface UpdateLearningModuleRequest {
  name?: string;
  moduleOrderNumber?: number;
  isActive?: boolean;
}

export interface CreateLessonRequest {
  name: string;
  text: string;
  orderNumber: number;
  imageUrls?: string[];
  videoUrls?: string[];
}

export interface UpdateLessonRequest {
  name?: string;
  text?: string;
  orderNumber?: number;
  imageUrls?: string[];
  videoUrls?: string[];
  isActive?: boolean;
}
