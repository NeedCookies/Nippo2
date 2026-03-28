import apiClient from '../api/client';
import type { EnrollmentResponse, LessonProgressResponse } from '../types';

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
};
