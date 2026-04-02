// DTO запросов для курсов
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
}

export interface UpdateLearningModuleRequest {
  name?: string;
  moduleOrderNumber?: number;
  isActive?: boolean;
}

export interface CreateLessonRequest {
  name: string;
  text?: string;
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

export interface CreateTestModuleRequest {
  name: string;
  maxAttempts: number;
}

export interface UpdateTestModuleRequest {
  name?: string;
  maxAttempts?: number;
}

export interface CreateQuestionRequest {
  questionText: string;
  rightAnswer?: string;
  isOpenEnded: boolean;
}

export interface UpdateQuestionRequest {
  questionId: string;
  questionText?: string;
  rightAnswer?: string;
  isOpenEnded?: boolean;
}

/** Тип для отображения связи между вопросом и связанным с ним уроков */
export interface QuestionLessonLinkDto {
  lessonId: string;
  lessonName: string;
  textPreview: string;
}

export interface GetQuestionLessonsResponse {
  questionId: string;
  lessons: QuestionLessonLinkDto[];
}

export interface UpdateQuestionLessonsRequest {
  lessonIds: string[];
}
