import apiClient from "../api/client";
import type {
  LearningModule,
  LearningModuleDto,
  PublicLearningModuleDto,
  Lesson,
  LessonDto,
  PublicLessonPreviewDto,
  CreateLearningModuleRequest,
  UpdateLearningModuleRequest,
  CreateLessonRequest,
  UpdateLessonRequest,
} from "../types";

export const learningModulesService = {
  // Learning Modules
  async getAllLearningModules(courseId: string, fullInfo = false) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/learningmodules`
      : `/courses/${courseId}/learningmodules/public`;
    const response =
      await apiClient.get<(LearningModuleDto | PublicLearningModuleDto)[]>(
        endpoint,
      );
    return response.data;
  },

  async getLearningModule(
    courseId: string,
    moduleId: string,
    fullInfo = false,
  ) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/learningmodules/${moduleId}`
      : `/courses/${courseId}/learningmodules/${moduleId}/public`;
    const response = await apiClient.get<
      LearningModuleDto | PublicLearningModuleDto
    >(endpoint);
    return response.data;
  },

  async createLearningModule(
    courseId: string,
    data: CreateLearningModuleRequest,
  ) {
    const response = await apiClient.post<LearningModule>(
      `/courses/${courseId}/learningmodules`,
      data,
    );
    return response.data;
  },

  async updateLearningModule(
    courseId: string,
    moduleId: string,
    data: UpdateLearningModuleRequest,
  ) {
    const response = await apiClient.put<LearningModule>(
      `/courses/${courseId}/learningmodules/${moduleId}`,
      data,
    );
    return response.data;
  },

  async deleteLearningModule(courseId: string, moduleId: string) {
    await apiClient.delete(`/courses/${courseId}/learningmodules/${moduleId}`);
  },

  // Lessons
  async getAllLessons(courseId: string, moduleId: string, fullInfo = false) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/learningmodules/${moduleId}/lessons`
      : `/courses/${courseId}/learningmodules/${moduleId}/lessons/public`;
    const response =
      await apiClient.get<(LessonDto | PublicLessonPreviewDto)[]>(endpoint);
    return response.data;
  },

  async getLesson(
    courseId: string,
    moduleId: string,
    lessonId: string,
    fullInfo = false,
  ) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/learningmodules/${moduleId}/lessons/${lessonId}`
      : `/courses/${courseId}/learningmodules/${moduleId}/lessons/${lessonId}/public`;
    const response = await apiClient.get<LessonDto | PublicLessonPreviewDto>(
      endpoint,
    );
    return response.data;
  },

  async createLesson(
    courseId: string,
    moduleId: string,
    data: CreateLessonRequest,
  ) {
    const response = await apiClient.post<Lesson>(
      `/courses/${courseId}/learningmodules/${moduleId}/lessons`,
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
      `/courses/${courseId}/learningmodules/${moduleId}/lessons/${lessonId}`,
      data,
    );
    return response.data;
  },

  async deleteLesson(courseId: string, moduleId: string, lessonId: string) {
    await apiClient.delete(
      `/courses/${courseId}/learningmodules/${moduleId}/lessons/${lessonId}`,
    );
  },
};
