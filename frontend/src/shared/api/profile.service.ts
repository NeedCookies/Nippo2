import apiClient from '../api/client';
import type { UserProfile, UpdateProfileRequest } from '../types';
import type { Course } from '../types';

export const profileService = {
  async getProfile(): Promise<UserProfile> {
    const response = await apiClient.get<UserProfile>('/profile');
    return response.data;
  },

  async updateProfile(data: UpdateProfileRequest): Promise<UserProfile> {
    const response = await apiClient.put<UserProfile>('/profile', data);
    return response.data;
  },

  async getAuthorCourses(): Promise<Course[]> {
    const response = await apiClient.get<Course[]>('/profile/courses');
    return response.data;
  },
};
