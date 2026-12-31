import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api, ApiError } from '../services/api';
import { HORSE_STATUS_LABELS, LEVEL_LABELS, type Horse, type HorseStatus, type PagedResult, type RidingLevel } from '../types';

export default function HorsesList() {
  const [data, setData] = useState<PagedResult<Horse> | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [search, setSearch] = useState('');
  const [status, setStatus] = useState<HorseStatus | ''>('');
  const [level, setLevel] = useState<RidingLevel | ''>('');
  const [page, setPage] = useState(1);

  const load = useCallback(() => {
    setLoading(true);
    setError(null);
    api.horses.list({ search, status, level, page, pageSize: 8 })
      .then(setData)
      .catch((e: ApiError) => setError(e.message))
      .finally(() => setLoading(false));
  }, [search, status, level, page]);

  useEffect(() => { load(); }, [load]);

  const onDelete = async (id: number) => {
    if (!confirm('למחוק את הסוס?')) return;
    try {
      await api.horses.remove(id);
      load();
    } catch (e) {
      setError((e as ApiError).message);
    }
  };

  return (
    <div className="card">
      <h2>סוסים</h2>
      <div className="toolbar">
        <input placeholder="חיפוש לפי שם" value={search}
               onChange={e => { setSearch(e.target.value); setPage(1); }} />
        <select value={status} onChange={e => { setStatus(e.target.value as HorseStatus | ''); setPage(1); }}>
          <option value="">כל הסטטוסים</option>
          {Object.entries(HORSE_STATUS_LABELS).map(([k, v]) => <option key={k} value={k}>{v}</option>)}
        </select>
        <select value={level} onChange={e => { setLevel(e.target.value as RidingLevel | ''); setPage(1); }}>
          <option value="">כל הרמות</option>
          {Object.entries(LEVEL_LABELS).map(([k, v]) => <option key={k} value={k}>{v}</option>)}
        </select>
        <Link to="/horses/new"><button className="primary">סוס חדש</button></Link>
      </div>

      {error && <div className="alert error">{error}</div>}
      {loading && <div className="muted">טוען...</div>}
      {data && data.items.length === 0 && <div className="muted">אין סוסים להצגה</div>}

      {data && data.items.length > 0 && (
        <>
          <table>
            <thead>
              <tr><th>שם</th><th>גיל</th><th>רמה</th><th>סטטוס</th><th>שיעורים</th><th>פעולות</th></tr>
            </thead>
            <tbody>
              {data.items.map(h => (
                <tr key={h.id}>
                  <td>{h.name}</td>
                  <td>{h.age}</td>
                  <td>{LEVEL_LABELS[h.level]}</td>
                  <td>
                    <span className={`badge ${h.status === 'Available' ? 'green' : h.status === 'InUse' ? 'blue' : 'red'}`}>
                      {HORSE_STATUS_LABELS[h.status]}
                    </span>
                  </td>
                  <td>{h.lessonCount}</td>
                  <td>
                    <Link to={`/horses/${h.id}/edit`}>עריכה</Link>
                    {' | '}
                    <a href="#" onClick={e => { e.preventDefault(); onDelete(h.id); }}>מחיקה</a>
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
