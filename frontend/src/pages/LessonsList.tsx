import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api, ApiError } from '../services/api';
import { LESSON_TYPE_LABELS, type Lesson, type LessonType, type PagedResult } from '../types';

export default function LessonsList() {
  const [data, setData] = useState<PagedResult<Lesson> | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [search, setSearch] = useState('');
  const [type, setType] = useState<LessonType | ''>('');
  const [from, setFrom] = useState('');
  const [to, setTo] = useState('');
  const [page, setPage] = useState(1);

  const load = useCallback(() => {
    setLoading(true);
    setError(null);
    api.lessons.list({ search, type, from, to, page, pageSize: 8 })
      .then(setData)
      .catch((e: ApiError) => setError(e.message))
      .finally(() => setLoading(false));
  }, [search, type, from, to, page]);

  useEffect(() => { load(); }, [load]);

  return (
    <div className="card">
      <h2>שיעורים</h2>
      <div className="toolbar">
        <input placeholder="חיפוש לפי כותרת" value={search}
               onChange={e => { setSearch(e.target.value); setPage(1); }} />
        <select value={type} onChange={e => { setType(e.target.value as LessonType | ''); setPage(1); }}>
          <option value="">כל הסוגים</option>
          {Object.entries(LESSON_TYPE_LABELS).map(([k, v]) => <option key={k} value={k}>{v}</option>)}
        </select>
        <label className="muted">מתאריך <input type="date" value={from}
               onChange={e => { setFrom(e.target.value); setPage(1); }} /></label>
        <label className="muted">עד <input type="date" value={to}
               onChange={e => { setTo(e.target.value); setPage(1); }} /></label>
      </div>

      {error && <div className="alert error">{error}</div>}
      {loading && <div className="muted">טוען...</div>}
      {data && data.items.length === 0 && <div className="muted">אין שיעורים להצגה</div>}

      {data && data.items.length > 0 && (
        <>
          <table>
            <thead>
              <tr>
                <th>כותרת</th><th>תאריך ושעה</th><th>סוג</th><th>מדריך</th><th>סוס</th>
                <th>תפוסה</th><th></th>
              </tr>
            </thead>
            <tbody>
              {data.items.map(l => (
                <tr key={l.id}>
                  <td>{l.title}</td>
                  <td>{new Date(l.startsAt).toLocaleString('he-IL')}</td>
                  <td>{LESSON_TYPE_LABELS[l.type]}</td>
                  <td>{l.instructorName}</td>
                  <td>{l.horseName}</td>
                  <td>
                    <span className={`badge ${l.availableSpots <= 0 ? 'red' : 'green'}`}>
                      {l.enrolledCount}/{l.maxCapacity}
                    </span>
                  </td>
                  <td><Link to={`/lessons/${l.id}/enrollments`}>רישומים</Link></td>
                </tr>
              ))}
            </tbody>
          </table>
          <div className="pagination">
            <button disabled={page <= 1} onClick={() => setPage(p => p - 1)}>הקודם</button>
            <span>עמוד {data.page} מתוך {data.totalPages} (סה״כ {data.totalCount})</span>
            <button disabled={page >= data.totalPages} onClick={() => setPage(p => p + 1)}>הבא</button>
          </div>
        </>
      )}
    </div>
  );
}
