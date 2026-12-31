import type {
  Student, StudentRequest, Horse, HorseRequest, Lesson, Enrollment,
  EnrollmentStats, PagedResult,
} from '../types';

const BASE = '/api';

export class ApiError extends Error {
  status: number;
  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

async function handle<T>(res: Response): Promise<T> {
  if (res.status === 204) return undefined as T;
  const text = await res.text();
  const data = text ? JSON.parse(text) : null;
  if (!res.ok) {
    // ProblemDetails: detail / title / errors
    const msg = data?.detail
      ?? (data?.errors ? Object.values(data.errors).flat().join(' ') : null)
      ?? data?.title
      ?? `שגיאה ${res.status}`;
    throw new ApiError(res.status, msg);
  }
  return data as T;
}

function qs(params: Record<string, unknown>): string {
  const p = new URLSearchParams();
  Object.entries(params).forEach(([k, v]) => {
    if (v !== undefined && v !== null && v !== '') p.set(k, String(v));
  });
  const s = p.toString();
  return s ? `?${s}` : '';
}

export const api = {
  students: {
    list: (q: Record<string, unknown>) =>
      fetch(`${BASE}/students${qs(q)}`).then(r => handle<PagedResult<Student>>(r)),
    get: (id: number) => fetch(`${BASE}/students/${id}`).then(r => handle<Student>(r)),
    create: (body: StudentRequest) =>
      fetch(`${BASE}/students`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body),
      }).then(r => handle<Student>(r)),
    update: (id: number, body: StudentRequest) =>
      fetch(`${BASE}/students/${id}`, {
        method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body),
      }).then(r => handle<Student>(r)),
    remove: (id: number) =>
      fetch(`${BASE}/students/${id}`, { method: 'DELETE' }).then(r => handle<void>(r)),
  },
  horses: {
    list: (q: Record<string, unknown>) =>
      fetch(`${BASE}/horses${qs(q)}`).then(r => handle<PagedResult<Horse>>(r)),
    get: (id: number) => fetch(`${BASE}/horses/${id}`).then(r => handle<Horse>(r)),
    create: (body: HorseRequest) =>
      fetch(`${BASE}/horses`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body),
      }).then(r => handle<Horse>(r)),
    update: (id: number, body: HorseRequest) =>
      fetch(`${BASE}/horses/${id}`, {
        method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body),
      }).then(r => handle<Horse>(r)),
    remove: (id: number) =>
      fetch(`${BASE}/horses/${id}`, { method: 'DELETE' }).then(r => handle<void>(r)),
  },
  lessons: {
    list: (q: Record<string, unknown>) =>
      fetch(`${BASE}/lessons${qs(q)}`).then(r => handle<PagedResult<Lesson>>(r)),
    get: (id: number) => fetch(`${BASE}/lessons/${id}`).then(r => handle<Lesson>(r)),
  },
  enrollments: {
    create: (studentId: number, lessonId: number) =>
      fetch(`${BASE}/enrollments`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ studentId, lessonId }),
      }).then(r => handle<Enrollment>(r)),
    byLesson: (lessonId: number) =>
      fetch(`${BASE}/enrollments/by-lesson/${lessonId}`).then(r => handle<Enrollment[]>(r)),
    cancel: (id: number) =>
      fetch(`${BASE}/enrollments/${id}/cancel`, { method: 'POST' }).then(r => handle<void>(r)),
    stats: () => fetch(`${BASE}/enrollments/stats`).then(r => handle<EnrollmentStats>(r)),
  },
};
