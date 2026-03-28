import apiClient from '../api/client';
import type { EnrollmentResponse, LessonProgressResponse, QuestionAnswerResponse } from '../types';

export interface QuestionAnswerRequest {
  questionId: string;
  answer: string;
}

export interface QuestionAttemptInfo {
  questionId: string;
  lastAnswer: string;
  isCorrect: boolean;
  attemptsCount: number;
  lastAttemptAt: string;
  grade?: number;
  isGraded: boolean;
  gradedAt?: string;
}

export interface TestModuleProgress {
  moduleId: string;
  totalQuestions: number;
  correctAnswers: number;
  incorrectAnswers: number;
}

export const enrollmentsService = {
  async getMyEnrollments(): Promise<EnrollmentResponse[]> {
    const response = await apiClient.get<EnrollmentResponse[]>('/enrollments/me');
    return response.data;
  },

  async getEnrollmentStatus(courseId: string): Promise<EnrollmentResponse> {
    const response = await apiClient.get<EnrollmentResponse>(`/enrollments/${courseId}`);
    return response.data;
  },

  async enroll(courseId: string): Promise<EnrollmentResponse> {
    const response = await apiClient.post<EnrollmentResponse>(`/enrollments/${courseId}`);
    return response.data;
  },

  async unenroll(courseId: string): Promise<void> {
    await apiClient.delete(`/enrollments/${courseId}`);
  },

  async markLessonCompleted(courseId: string, lessonId: string): Promise<LessonProgressResponse> {
    const response = await apiClient.post<LessonProgressResponse>(
      `/enrollments/${courseId}/lessons/${lessonId}/complete`
    );
    return response.data;
  },

  async getCourseProgress(courseId: string): Promise<LessonProgressResponse[]> {
    const response = await apiClient.get<LessonProgressResponse[]>(
      `/enrollments/${courseId}/progress`
    );
    return response.data;
  },

  async submitAnswer(courseId: string, request: QuestionAnswerRequest): Promise<QuestionAnswerResponse> {
    const response = await apiClient.post<QuestionAnswerResponse>(
      `/enrollments/${courseId}/questions/answer`,
      request
    );
    return response.data;
  },

  async getQuestionAttempts(courseId: string): Promise<QuestionAttemptInfo[]> {
    const response = await apiClient.get<QuestionAttemptInfo[]>(
      `/enrollments/${courseId}/questions/attempts`
    );
    return response.data;
  },
};
