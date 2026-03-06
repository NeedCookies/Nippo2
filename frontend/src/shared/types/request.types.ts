// DTO запросов для курсов
export interface CreateCourseRequest {
  name: string;
  description: string;
}

export interface UpdateCourseRequest {
  name?: string;
  description?: string;
}

export interface CreateLearningModuleRequest {
  name: string;
}

export interface UpdateLearningModuleRequest {
  name?: string;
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
  imageUrls?: string[];
  videoUrls?: string[];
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
  rightAnswer: string;
}

export interface UpdateQuestionRequest {
  questionText?: string;
  rightAnswer?: string;
}
