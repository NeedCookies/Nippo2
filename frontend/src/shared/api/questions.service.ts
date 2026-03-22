import apiClient from '../api/client';
import type {
  Question,
  UpdateQuestionRequest,
} from '../types';

export const questionsService = {
  async updateQuestion(data: UpdateQuestionRequest) {
    const response = await apiClient.put<Question>(
      `/questions/${data.questionId}`,
      data
    );
    return response.data;
  },
};
