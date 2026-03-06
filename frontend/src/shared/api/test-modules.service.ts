import apiClient from '../api/client';
import type {
  TestModule,
  TestModuleDto,
  PublicTestModuleDto,
  Question,
  QuestionDto,
  PublicQuestionPreviewDto,
  CreateTestModuleRequest,
  UpdateTestModuleRequest,
  CreateQuestionRequest,
  UpdateQuestionRequest,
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
    const response = await apiClient.post<TestModule>(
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
    const response = await apiClient.put<TestModule>(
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
    const response = await apiClient.post<Question>(
      `/courses/${courseId}/testmodules/${moduleId}/questions`,
      data
    );
    return response.data;
  },

  async updateQuestion(
    courseId: string,
    moduleId: string,
    questionId: string,
    data: UpdateQuestionRequest
  ) {
    const response = await apiClient.put<Question>(
      `/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}`,
      data
    );
    return response.data;
  },

  async deleteQuestion(courseId: string, moduleId: string, questionId: string) {
    await apiClient.delete(`/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}`);
  },
};
