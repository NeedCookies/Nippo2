import { create } from 'zustand';
import { enrollmentsService } from '../../shared/api/services';
import type { EnrollmentResponse, LessonProgressResponse } from '../../shared/types';

interface EnrollmentsState {
  enrollments: EnrollmentResponse[];
  currentEnrollment: EnrollmentResponse | null;
  lessonProgress: LessonProgressResponse[];
  isLoading: boolean;
  error: string | null;

  fetchMyEnrollments: () => Promise<void>;
  fetchEnrollmentStatus: (courseId: string) => Promise<void>;
  enroll: (courseId: string) => Promise<void>;
  unenroll: (courseId: string) => Promise<void>;
  markLessonCompleted: (courseId: string, lessonId: string) => Promise<void>;
  fetchCourseProgress: (courseId: string) => Promise<void>;
  clearError: () => void;
}

export const useEnrollmentsStore = create<EnrollmentsState>((set, get) => ({
  enrollments: [],
  currentEnrollment: null,
  lessonProgress: [],
  isLoading: false,
  error: null,

  fetchMyEnrollments: async () => {
    set({ isLoading: true, error: null });
    try {
      const enrollments = await enrollmentsService.getMyEnrollments();
      set({ enrollments, isLoading: false });
    } catch (error) {
      set({ 
        error: error instanceof Error ? error.message : 'Ошибка загрузки записей',
        isLoading: false 
      });
    }
  },

  fetchEnrollmentStatus: async (courseId: string) => {
    set({ isLoading: true, error: null });
    try {
      const enrollment = await enrollmentsService.getEnrollmentStatus(courseId);
      set({ currentEnrollment: enrollment, isLoading: false });
    } catch {
      set({ currentEnrollment: null, isLoading: false });
    }
  },

  enroll: async (courseId: string) => {
    set({ isLoading: true, error: null });
    try {
      const enrollment = await enrollmentsService.enroll(courseId);
      set((state) => ({
        enrollments: [...state.enrollments, enrollment],
        currentEnrollment: enrollment,
        isLoading: false,
      }));
    } catch (error) {
      set({ 
        error: error instanceof Error ? error.message : 'Ошибка записи на курс',
        isLoading: false 
      });
      throw error;
    }
  },

  unenroll: async (courseId: string) => {
    set({ isLoading: true, error: null });
    try {
      await enrollmentsService.unenroll(courseId);
      set((state) => ({
        enrollments: state.enrollments.filter((e) => e.courseId !== courseId),
        currentEnrollment: null,
        isLoading: false,
      }));
    } catch (error) {
      set({ 
        error: error instanceof Error ? error.message : 'Ошибка отписки от курса',
        isLoading: false 
      });
      throw error;
    }
  },

  markLessonCompleted: async (courseId: string, lessonId: string) => {
    set({ isLoading: true, error: null });
    try {
      const progress = await enrollmentsService.markLessonCompleted(courseId, lessonId);
      set((state) => ({
        lessonProgress: [...state.lessonProgress.filter((p) => p.lessonId !== lessonId), progress],
        isLoading: false,
      }));
      await get().fetchEnrollmentStatus(courseId);
      await get().fetchMyEnrollments();
    } catch (error) {
      set({ 
        error: error instanceof Error ? error.message : 'Ошибка отметки урока',
        isLoading: false 
      });
      throw error;
    }
  },

  fetchCourseProgress: async (courseId: string) => {
    set({ isLoading: true, error: null });
    try {
      const progress = await enrollmentsService.getCourseProgress(courseId);
      set({ lessonProgress: progress, isLoading: false });
    } catch (error) {
      set({ 
        error: error instanceof Error ? error.message : 'Ошибка загрузки прогресса',
        isLoading: false 
      });
    }
  },

  clearError: () => set({ error: null }),
}));
