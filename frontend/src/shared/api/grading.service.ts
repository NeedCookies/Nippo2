import apiClient from '../api/client';

export interface StudentAnswerDto {
  attemptId: string;
  enrollmentId: string;
  studentName: string;
  studentEmail: string;
  answer: string;
  grade?: number;
  isGraded: boolean;
  gradedAt?: string;
  submittedAt: string;
}

export interface GradeAnswerRequest {
  grade: number;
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
};
