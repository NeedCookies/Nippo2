import apiClient from "../api/client";

export type VerificationSessionStatus =
  | "Created"
  | "InProgress"
  | "Completed"
  | "Cancelled";

export interface GeneratedQuestionDto {
  id: string;
  text: string;
  expectedKeywords: string[];
  difficulty: string;
  focusArea: string;
  orderNumber: number;
}

export interface VerificationSessionDto {
  id: string;
  attemptId: string;
  questionsCount: number;
  difficulty: string;
  status: VerificationSessionStatus;
  createdAt: string;
  startedAt?: string;
  completedAt?: string;
  questions: GeneratedQuestionDto[];
}

export interface CreateVerificationSessionRequest {
  attemptId: string;
  questionsCount: number;
  difficulty: DifficultyLevel;
}

export type DifficultyLevel = "easy" | "medium" | "hard";

export const verificationSessionService = {
  /**
   * Создать сессию проверки с генерацией вопросов через AI
   */
  async createSession(
    request: CreateVerificationSessionRequest,
  ): Promise<VerificationSessionDto> {
    const response = await apiClient.post<VerificationSessionDto>(
      "/sessions/verification",
      request,
    );
    return response.data;
  },

  /**
   * Получить сессию по ID
   */
  async getSession(sessionId: string): Promise<VerificationSessionDto> {
    const response = await apiClient.get<VerificationSessionDto>(
      `/sessions/${sessionId}`,
    );
    return response.data;
  },

  /**
   * Получить сессию по AttemptId (если существует)
   */
  async getSessionByAttemptId(
    attemptId: string,
  ): Promise<VerificationSessionDto | null> {
    try {
      const response = await apiClient.get<VerificationSessionDto>(
        `/sessions/by-attempt/${attemptId}`,
      );
      return response.data;
    } catch {
      return null;
    }
  },

  /**
   * Начать сессию
   */
  async startSession(sessionId: string): Promise<VerificationSessionDto> {
    const response = await apiClient.post<VerificationSessionDto>(
      `/sessions/${sessionId}/start`,
    );
    return response.data;
  },

  /**
   * Завершить сессию
   */
  async completeSession(sessionId: string): Promise<VerificationSessionDto> {
    const response = await apiClient.post<VerificationSessionDto>(
      `/sessions/${sessionId}/complete`,
    );
    return response.data;
  },

  /**
   * Отменить сессию
   */
  async cancelSession(sessionId: string): Promise<void> {
    await apiClient.delete(`/sessions/${sessionId}`);
  },

  /**
   * Перегенерировать вопросы сессии
   */
  async regenerateQuestions(
    sessionId: string,
    questionsCount?: number,
    difficulty?: DifficultyLevel,
  ): Promise<VerificationSessionDto> {
    const response = await apiClient.post<VerificationSessionDto>(
      `/sessions/${sessionId}/regenerate`,
      {
        questionsCount: questionsCount ?? null,
        difficulty: difficulty ?? null,
      },
    );
    return response.data;
  },
};
