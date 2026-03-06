import apiClient from '../api/client';
import type { LoginRequest, LoginResponse, RegisterRequest, User } from '../types';

export const authService = {
  async register(data: RegisterRequest) {
    const response = await apiClient.post('/auth/register', data);
    return response.data as User;
  },

  async login(data: LoginRequest) {
    const response = await apiClient.post<LoginResponse>('/auth/login', data);
    if (response.data.token) {
      localStorage.setItem('token', response.data.token);
    }
    return response.data;
  },

  logout() {
    localStorage.removeItem('token');
  },

  getCurrentUser(): User | null {
    const token = localStorage.getItem('token');
    if (!token) return null;

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return {
        id: payload.sub || payload.nameid,
        email: payload.email,
        role: payload.role,
      };
    } catch {
      return null;
    }
  },

  isAuthenticated(): boolean {
    return !!this.getCurrentUser();
  },
};
