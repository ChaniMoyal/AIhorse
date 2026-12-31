export type RidingLevel = 'Beginner' | 'Intermediate' | 'Advanced';
export type HorseStatus = 'Available' | 'InUse' | 'Unavailable';
export type LessonType = 'Group' | 'Private' | 'Jumping' | 'Dressage';
export type EnrollmentStatus = 'Registered' | 'Cancelled' | 'Completed';

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface Student {
  id: number;
  fullName: string;
  birthDate: string;
  phone: string;
  level: RidingLevel;
  notes?: string | null;
  enrollmentCount: number;
}

export interface StudentRequest {
  fullName: string;
  birthDate: string;
  phone: string;
  level: RidingLevel;
  notes?: string | null;
}

export interface Horse {
  id: number;
  name: string;
  age: number;
  level: RidingLevel;
  status: HorseStatus;
  lessonCount: number;
}

export interface HorseRequest {
  name: string;
  age: number;
  level: RidingLevel;
  status: HorseStatus;
}

export interface Lesson {
  id: number;
  title: string;
  startsAt: string;
  durationMinutes: number;
  type: LessonType;
  maxCapacity: number;
  instructorId: number;
  instructorName: string;
  horseId: number;
  horseName: string;
  enrolledCount: number;
  availableSpots: number;
}

export interface Enrollment {
  id: number;
  studentId: number;
  studentName: string;
  lessonId: number;
  lessonTitle: string;
  lessonStartsAt: string;
  status: EnrollmentStatus;
  enrolledAt: string;
}

export interface EnrollmentStats {
  totalStudents: number;
  totalHorses: number;
  totalLessons: number;
  totalEnrollments: number;
  activeEnrollments: number;
  fullLessons: number;
  averageFillRate: number;
}

export const LEVEL_LABELS: Record<RidingLevel, string> = {
  Beginner: 'מתחיל',
  Intermediate: 'בינוני',
  Advanced: 'מתקדם',
};

export const HORSE_STATUS_LABELS: Record<HorseStatus, string> = {
  Available: 'זמין',
  InUse: 'בשימוש',
  Unavailable: 'לא זמין',
};

export const LESSON_TYPE_LABELS: Record<LessonType, string> = {
  Group: 'קבוצתי',
  Private: 'פרטי',
  Jumping: 'קפיצות',
  Dressage: 'דרסאז׳',
};

export const ENROLLMENT_STATUS_LABELS: Record<EnrollmentStatus, string> = {
  Registered: 'רשום',
  Cancelled: 'בוטל',
  Completed: 'הושלם',
};
