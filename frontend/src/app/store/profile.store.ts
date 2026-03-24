import { create } from 'zustand';
import { profileService, coursesService } from '../../shared/api/services';
import type { UserProfile, UpdateProfileRequest, Course, CreateCourseRequest } from '../../shared/types';

interface ProfileState {
  profile: UserProfile | null;
  authorCourses: Course[];
  isLoading: boolean;
  error: string | null;

  fetchProfile: () => Promise<void>;
  updateProfile: (data: UpdateProfileRequest) => Promise<void>;
  fetchAuthorCourses: () => Promise<void>;
  createCourse: (data: CreateCourseRequest) => Promise<Course>;
  updateCourse: (id: string, data: CreateCourseRequest) => Promise<Course>;
  deleteCourse: (id: string) => Promise<void>;
  publishCourse: (id: string) => Promise<Course>;
  unpublishCourse: (id: string) => Promise<Course>;
  clearError: () => void;
}

export const useProfileStore = create<ProfileState>((set) => ({
  profile: null,
  authorCourses: [],
  isLoading: false,
  error: null,

  fetchProfile: async () => {
    set({ isLoading: true, error: null });
    try {
      const profile = await profileService.getProfile();
      set({ profile, isLoading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Ошибка загрузки профиля',
        isLoading: false,
      });
    }
  },

  updateProfile: async (data: UpdateProfileRequest) => {
    set({ isLoading: true, error: null });
    try {
      const profile = await profileService.updateProfile(data);
      set({ profile, isLoading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Ошибка обновления профиля',
        isLoading: false,
      });
      throw error;
    }
  },

  fetchAuthorCourses: async () => {
    set({ isLoading: true, error: null });
    try {
      const courses = await profileService.getAuthorCourses();
      set({ authorCourses: courses, isLoading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Ошибка загрузки курсов',
        isLoading: false,
      });
    }
  },

  createCourse: async (data: CreateCourseRequest) => {
    const course = await coursesService.createCourse(data);
    set((state) => ({
      authorCourses: [...state.authorCourses, course],
    }));
    return course;
  },

  updateCourse: async (id: string, data: CreateCourseRequest) => {
    const course = await coursesService.updateCourse(id, data);
    set((state) => ({
      authorCourses: state.authorCourses.map((c) => (c.id === id ? course : c)),
    }));
    return course;
  },

  deleteCourse: async (id: string) => {
    await coursesService.deleteCourse(id);
    set((state) => ({
      authorCourses: state.authorCourses.filter((c) => c.id !== id),
    }));
  },

  publishCourse: async (id: string) => {
    set({ isLoading: true, error: null });
    try {
      const course = await coursesService.publishCourse(id);
      set((state) => ({
        authorCourses: state.authorCourses.map((c) => (c.id === id ? course : c)),
        isLoading: false,
      }));
      return course;
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : "Ошибка публикации курса",
        isLoading: false,
      });
      throw error;
    }
  },

  unpublishCourse: async (id: string) => {
    set({ isLoading: true, error: null });
    try {
      const course = await coursesService.unpublishCourse(id);
      set((state) => ({
        authorCourses: state.authorCourses.map((c) => (c.id === id ? course : c)),
        isLoading: false,
      }));
      return course;
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : "Ошибка скрытия курса",
        isLoading: false,
      });
      throw error;
    }
  },

  clearError: () => {
    set({ error: null });
  },
}));
