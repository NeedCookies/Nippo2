import apiClient from "../api/client";
import type {
  Lesson,
  LessonDto,
  PublicLessonPreviewDto,
  CreateLessonRequest,
  UpdateLessonRequest,
} from "../types";

export const lessonsService = {
  async getAllLessons(courseId: string, fullInfo = false) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/lessons`
      : `/courses/${courseId}/lessons/public`;
    const response =
      await apiClient.get<(LessonDto | PublicLessonPreviewDto)[]>(endpoint);
    return response.data;
  },

  async getLesson(courseId: string, lessonId: string, fullInfo = false) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/lessons/${lessonId}`
      : `/courses/${courseId}/lessons/${lessonId}/public`;
    const response = await apiClient.get<LessonDto | PublicLessonPreviewDto>(
      endpoint,
    );
    return response.data;
  },

  async getLessonsByModule(
    courseId: string,
    moduleId: string,
    fullInfo = false,
  ) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/lessons/learningmodules/${moduleId}`
      : `/courses/${courseId}/lessons/learningmodules/${moduleId}/public`;
    const response =
      await apiClient.get<(LessonDto | PublicLessonPreviewDto)[]>(endpoint);
    return response.data;
  },

  async createLesson(
    courseId: string,
    moduleId: string,
    data: CreateLessonRequest,
  ) {
    const response = await apiClient.post<Lesson>(
      `/courses/${courseId}/lessons/learningmodules/${moduleId}`,
      data,
    );
    return response.data;
  },

  async updateLesson(
    courseId: string,
    moduleId: string,
    lessonId: string,
    data: UpdateLessonRequest,
  ) {
    const response = await apiClient.put<Lesson>(
      `/courses/${courseId}/lessons/${moduleId}/lessons/${lessonId}`,
      data,
    );
    return response.data;
  },

  async deleteLesson(courseId: string, moduleId: string, lessonId: string) {
    await apiClient.delete(
      `/courses/${courseId}/lessons/${moduleId}/lessons/${lessonId}`,
    );
  },
};
