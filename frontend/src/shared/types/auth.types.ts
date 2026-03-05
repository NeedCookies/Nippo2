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
