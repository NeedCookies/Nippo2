import { create } from 'zustand';
import { coursesService } from '../../shared/api/services';
import type { Course, GetCoursesParams } from '../../shared/types';

interface CoursesState {
  courses: Course[];
  totalCount: number;
  page: number;
  pageSize: number;
  isLoading: boolean;
  error: string | null;
  searchQuery: string;

  fetchCourses: (params?: GetCoursesParams) => Promise<void>;
  setSearchQuery: (query: string) => void;
  clearError: () => void;
}

export const useCoursesStore = create<CoursesState>((set, get) => ({
  courses: [],
  totalCount: 0,
  page: 1,
  pageSize: 20,
  isLoading: false,
  error: null,
  searchQuery: '',

  fetchCourses: async (params?: GetCoursesParams) => {
    set({ isLoading: true, error: null });
    try {
      const search = params?.search ?? get().searchQuery;
      const response = await coursesService.getCourses({
        page: params?.page || 1,
        pageSize: params?.pageSize || 20,
        search,
      });
      
      set({
        courses: response.data,
        totalCount: response.totalCount,
        page: response.page,
        pageSize: response.pageSize,
        isLoading: false,
      });
    } catch (error) {
      set({ 
        error: error instanceof Error ? error.message : 'Ошибка загрузки курсов',
        isLoading: false 
      });
    }
  },

  setSearchQuery: (query: string) => {
    set({ searchQuery: query });
  },

  clearError: () => {
    set({ error: null });
  },
}));
