import { useCallback, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api, ApiError } from '../services/api';
import { ENROLLMENT_STATUS_LABELS, type Enrollment, type Lesson, type Student } from '../types';

export default function LessonEnrollments() {
  const { id } = useParams();
  const lessonId = Number(id);

  const [lesson, setLesson] = useState<Lesson | null>(null);
  const [enrollments, setEnrollments] = useState<Enrollment[]>([]);
  const [students, setStudents] = useState<Student[]>([]);
  const [studentId, setStudentId] = useState<number | ''>('');
  const [error, setError] = useState<string | null>(null);
  const [message, setMessage] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const load = useCallback(() => {
    setLoading(true);
    setError(null);
    Promise.all([
      api.lessons.get(lessonId),
      api.enrollments.byLesson(lessonId),
      api.students.list({ page: 1, pageSize: 100 }),
    ])
      .then(([l, e, s]) => { setLesson(l); setEnrollments(e); setStudents(s.items); })
      .catch((e: ApiError) => setError(e.message))
      .finally(() => setLoading(false));
  }, [lessonId]);

  useEffect(() => { load(); }, [load]);

  const onEnroll = async () => {
    if (!studentId) return;
    setError(null);
    setMessage(null);
    try {
      await api.enrollments.create(Number(studentId), lessonId);
      setMessage('הרישום בוצע בהצלחה');
      setStudentId('');
      load();
    } catch (e) {
      setError((e as ApiError).message);
    }
  };

  const onCancel = async (enrollmentId: number) => {
    setError(null);
    setMessage(null);
    try {
      await api.enrollments.cancel(enrollmentId);
      setMessage('הרישום בוטל');
      load();
    } catch (e) {
      setError((e as ApiError).message);
    }
  };

  return (
    <div className="card">
      <p><Link to="/lessons">← חזרה לשיעורים</Link></p>
      <h2>{lesson ? `${lesson.title} — ${new Date(lesson.startsAt).toLocaleString('he-IL')}` : 'שיעור'}</h2>

      {lesson && (
        <p className="muted">
          תפוסה: {lesson.enrolledCount}/{lesson.maxCapacity} · מקומות פנויים: {lesson.availableSpots}
          {lesson.availableSpots <= 0 && <span className="badge red" style={{ marginRight: 8 }}>השיעור מלא</span>}
        </p>
      )}

      {error && <div className="alert error">{error}</div>}
      {message && <div className="alert success">{message}</div>}

      <div className="toolbar">
        <select value={studentId} onChange={e => setStudentId(e.target.value ? Number(e.target.value) : '')}>
          <option value="">בחר תלמיד לרישום</option>
          {students.map(s => <option key={s.id} value={s.id}>{s.fullName}</option>)}
        </select>
        <button className="primary" onClick={onEnroll} disabled={!studentId}>רישום לשיעור</button>
      </div>

      {loading && <div className="muted">טוען...</div>}
      {!loading && enrollments.length === 0 && <div className="muted">אין רישומים לשיעור זה</div>}

      {enrollments.length > 0 && (
        <table>
          <thead>
            <tr><th>תלמיד</th><th>סטטוס</th><th>תאריך רישום</th><th>פעולות</th></tr>
          </thead>
          <tbody>
            {enrollments.map(e => (
              <tr key={e.id}>
                <td>{e.studentName}</td>
                <td>
                  <span className={`badge ${e.status === 'Registered' ? 'green' : e.status === 'Cancelled' ? 'gray' : 'blue'}`}>
                    {ENROLLMENT_STATUS_LABELS[e.status]}
                  </span>
                </td>
                <td>{new Date(e.enrolledAt).toLocaleDateString('he-IL')}</td>
                <td>
                  {e.status === 'Registered' && (
                    <a href="#" onClick={ev => { ev.preventDefault(); onCancel(e.id); }}>ביטול רישום</a>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}
