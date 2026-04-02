import apiClient from '../api/client';
import type { Course, CreateCourseRequest, UpdateCourseRequest, CourseWithModulesDto, LessonDto } from '../types';

export interface GetCoursesParams {
  page?: number;
  pageSize?: number;
  search?: string;
}

export interface CoursesResponse {
  data: Course[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export const coursesService = {
  async getCourses(params?: GetCoursesParams): Promise<CoursesResponse> {
    const response = await apiClient.get<Course[]>('/courses', {
      params: {
        page: params?.page || 1,
        pageSize: params?.pageSize || 20,
        search: params?.search,
      },
    });

    const totalCount = parseInt(response.headers['x-total-count'] || '0', 10);
    const page = parseInt(response.headers['x-page'] || '1', 10);
    const pageSize = parseInt(response.headers['x-page-size'] || '20', 10);

    return {
      data: response.data,
      totalCount,
      page,
      pageSize,
    };
  },

  async getCourseById(id: string) {
    const response = await apiClient.get<Course>(`/courses/${id}`);
    return response.data;
  },

  async getCourseByIdWithLessons(id: string) {
    const response = await apiClient.get<CourseWithModulesDto>(`/courses/${id}/with-lessons`);
    return response.data;
  },

  async getCourseLessons(id: string): Promise<LessonDto[]> {
    const response = await apiClient.get<LessonDto[]>(`/courses/${id}/lessons`);
    return response.data;
  },

  async createCourse(data: CreateCourseRequest) {
    const response = await apiClient.post<Course>('/courses', data);
    return response.data;
  },

  async updateCourse(id: string, data: UpdateCourseRequest) {
    const response = await apiClient.put<Course>(`/courses/${id}`, data);
    return response.data;
  },

  async deleteCourse(id: string) {
    await apiClient.delete(`/courses/${id}`);
  },

  async restoreCourse(id: string) {
    await apiClient.patch(`/courses/${id}/restore`);
  },

  async publishCourse(id: string) {
    const response = await apiClient.patch<Course>(`/courses/${id}/publish`);
    return response.data;
  },

  async unpublishCourse(id: string) {
    const response = await apiClient.patch<Course>(`/courses/${id}/unpublish`);
    return response.data;
  },
};
