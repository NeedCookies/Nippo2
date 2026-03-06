// Типы для аутентификации
export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  nickname: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  id: string;
  email: string;
  role: string;
}

export interface User {
  id: string;
  email: string;
  role: 'Student' | 'Author' | 'Admin';
}

export interface UserProfile {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  nickname: string;
  role: 'Student' | 'Author' | 'Admin';
  createdAt: string;
  updatedAt: string;
}

export interface UpdateProfileRequest {
  firstName?: string;
  lastName?: string;
  nickname?: string;
  email?: string;
}
