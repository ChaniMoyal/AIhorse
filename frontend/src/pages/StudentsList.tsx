import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api, ApiError } from '../services/api';
import { LEVEL_LABELS, type PagedResult, type RidingLevel, type Student } from '../types';

export default function StudentsList() {
  const [data, setData] = useState<PagedResult<Student> | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [search, setSearch] = useState('');
  const [level, setLevel] = useState<RidingLevel | ''>('');
  const [page, setPage] = useState(1);
  const [sortBy, setSortBy] = useState('fullName');
  const [desc, setDesc] = useState(false);

  const load = useCallback(() => {
    setLoading(true);
    setError(null);
    api.students.list({ search, level, page, pageSize: 8, sortBy, desc })
      .then(setData)
      .catch((e: ApiError) => setError(e.message))
      .finally(() => setLoading(false));
  }, [search, level, page, sortBy, desc]);

  useEffect(() => { load(); }, [load]);

  const onDelete = async (id: number) => {
    if (!confirm('למחוק את התלמיד?')) return;
    try {
      await api.students.remove(id);
      load();
    } catch (e) {
      setError((e as ApiError).message);
    }
  };

  return (
    <div className="card">
      <h2>תלמידים</h2>
      <div className="toolbar">
        <input placeholder="חיפוש לפי שם או טלפון" value={search}
               onChange={e => { setSearch(e.target.value); setPage(1); }} />
        <select value={level} onChange={e => { setLevel(e.target.value as RidingLevel | ''); setPage(1); }}>
          <option value="">כל הרמות</option>
          {Object.entries(LEVEL_LABELS).map(([k, v]) => <option key={k} value={k}>{v}</option>)}
        </select>
        <select value={sortBy} onChange={e => setSortBy(e.target.value)}>
          <option value="fullName">מיון לפי שם</option>
          <option value="level">מיון לפי רמה</option>
          <option value="birthDate">מיון לפי תאריך לידה</option>
        </select>
        <button onClick={() => setDesc(d => !d)}>{desc ? 'יורד ↓' : 'עולה ↑'}</button>
        <Link to="/students/new"><button className="primary">תלמיד חדש</button></Link>
      </div>

      {error && <div className="alert error">{error}</div>}
      {loading && <div className="muted">טוען...</div>}

      {data && data.items.length === 0 && <div className="muted">אין תלמידים להצגה</div>}

      {data && data.items.length > 0 && (
        <>
          <table>
            <thead>
              <tr>
                <th>שם מלא</th><th>טלפון</th><th>רמה</th><th>תאריך לידה</th><th>רישומים</th><th>פעולות</th>
              </tr>
            </thead>
            <tbody>
              {data.items.map(s => (
                <tr key={s.id}>
                  <td>{s.fullName}</td>
                  <td>{s.phone}</td>
                  <td><span className="badge blue">{LEVEL_LABELS[s.level]}</span></td>
                  <td>{s.birthDate}</td>
                  <td>{s.enrollmentCount}</td>
                  <td>
                    <Link to={`/students/${s.id}/edit`}>עריכה</Link>
                    {' | '}
                    <a href="#" onClick={e => { e.preventDefault(); onDelete(s.id); }}>מחיקה</a>
                  </td>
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
