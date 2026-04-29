import apiClient from '../api/client';

export interface StudentAnswerDto {
  attemptId: string;
  enrollmentId: string;
  studentName: string;
  studentEmail: string;
  answer: string;
  grade?: number;
  aiComment?: string;
  isGraded: boolean;
  gradedAt?: string;
  submittedAt: string;
}

export interface GradeAnswerRequest {
  grade: number;
}

export interface AiGradeResponse {
  grade: number;
  aiComment: string;
  criteria: Array<{
    name: string;
    grade: number;
    comment: string;
  }>;
  overallComment: string;
}

export const gradingService = {
  async getStudentAnswers(courseId: string, moduleId: string, questionId: string): Promise<StudentAnswerDto[]> {
    const response = await apiClient.get<StudentAnswerDto[]>(
      `/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}/answers`
    );
    return response.data;
  },

  async gradeAnswer(courseId: string, moduleId: string, questionId: string, attemptId: string, grade: number): Promise<void> {
    await apiClient.post(
      `/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}/answers/${attemptId}/grade`,
      { grade } as GradeAnswerRequest
    );
  },

  async gradeWithAi(courseId: string, moduleId: string, questionId: string, attemptId: string): Promise<AiGradeResponse> {
    const response = await apiClient.post<AiGradeResponse>(
      `/courses/${courseId}/testmodules/${moduleId}/questions/${questionId}/attempts/${attemptId}/ai-grade`
    );
    return response.data;
  },
};
