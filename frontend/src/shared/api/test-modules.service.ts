import apiClient from '../api/client';
import type {
  TestModuleDto,
  PublicTestModuleDto,
  QuestionDto,
  PublicQuestionPreviewDto,
  CreateTestModuleRequest,
  UpdateTestModuleRequest,
  CreateQuestionRequest,
  UpdateQuestionRequest,
  GetQuestionLessonsResponse,
  UpdateQuestionLessonsRequest,
} from '../types';

export const testModulesService = {
  // Test Modules
  async getAllTestModules(courseId: string, fullInfo = false) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/testmodules`
      : `/courses/${courseId}/testmodules/public`;
    const response = await apiClient.get<(TestModuleDto | PublicTestModuleDto)[]>(endpoint);
    return response.data;
  },

  async getTestModule(courseId: string, moduleId: string, fullInfo = false) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/testmodules/${moduleId}`
      : `/courses/${courseId}/testmodules/${moduleId}/public`;
    const response = await apiClient.get<TestModuleDto | PublicTestModuleDto>(endpoint);
    return response.data;
  },

  async createTestModule(courseId: string, data: CreateTestModuleRequest) {
    const response = await apiClient.post<TestModuleDto>(
      `/courses/${courseId}/testmodules`,
      data
    );
    return response.data;
  },

  async updateTestModule(
    courseId: string,
    moduleId: string,
    data: UpdateTestModuleRequest
  ) {
    const response = await apiClient.put<TestModuleDto>(
      `/courses/${courseId}/testmodules/${moduleId}`,
      data
    );
    return response.data;
  },

  async deleteTestModule(courseId: string, moduleId: string) {
    await apiClient.delete(`/courses/${courseId}/testmodules/${moduleId}`);
  },

  // Questions
  async getAllQuestions(courseId: string, moduleId: string, fullInfo = false) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/testmodules/${moduleId}/questions`
      : `/courses/${courseId}/testmodules/${moduleId}/questions/public`;
    const response = await apiClient.get<(QuestionDto | PublicQuestionPreviewDto)[]>(endpoint);
    return response.data;
  },

  async getQuestion(courseId: string, moduleId: string, questionId: string, fullInfo = false) {
    const endpoint = fullInfo
      ? `/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}`
      : `/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}/public`;
    const response = await apiClient.get<QuestionDto | PublicQuestionPreviewDto>(endpoint);
    return response.data;
  },

  async createQuestion(courseId: string, moduleId: string, data: CreateQuestionRequest) {
    const response = await apiClient.post<QuestionDto>(
      `/courses/${courseId}/testmodules/${moduleId}/questions`,
      data
    );
    return response.data;
  },

  async updateQuestion(
    courseId: string,
    moduleId: string,
    data: UpdateQuestionRequest
  ) {
    const response = await apiClient.put<QuestionDto>(
      `/courses/${courseId}/testmodules/${moduleId}/questions`,
      data
    );
    return response.data;
  },

  async deleteQuestion(courseId: string, moduleId: string, questionId: string) {
    await apiClient.delete(`/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}`);
  },

  /**
   * Получение связанных с вопросом уроков. Такие связанные уроки указывает сам автор.
   * @param courseId
   * @param moduleId
   * @param questionId
   * @returns
   */
  async getQuestionLessons(courseId: string, moduleId: string, questionId: string) {
    const response = await apiClient.get<GetQuestionLessonsResponse>(
      `/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}/lessons`
    );
    return response.data;
  },

  /**
   *
   * @param courseId Обновление связанных с вопросом уроков от лица автора курса.
   * @param moduleId
   * @param questionId
   * @param lessonIds
   * @returns
   */
  async updateQuestionLessons(
    courseId: string,
    moduleId: string,
    questionId: string,
    lessonIds: string[]
  ) {
    const response = await apiClient.put<GetQuestionLessonsResponse>(
      `/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}/lessons`,
      { lessonIds } as UpdateQuestionLessonsRequest
    );
    return response.data;
  },
};
