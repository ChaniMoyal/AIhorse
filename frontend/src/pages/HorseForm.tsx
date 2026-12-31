import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { api, ApiError } from '../services/api';
import { HORSE_STATUS_LABELS, LEVEL_LABELS, type HorseRequest, type HorseStatus, type RidingLevel } from '../types';

export default function HorseForm() {
  const { id } = useParams();
  const isEdit = !!id;
  const navigate = useNavigate();

  const [form, setForm] = useState<HorseRequest>({
    name: '', age: 5, level: 'Beginner', status: 'Available',
  });
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [serverError, setServerError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (isEdit) {
      api.horses.get(Number(id))
        .then(h => setForm({ name: h.name, age: h.age, level: h.level, status: h.status }))
        .catch((e: ApiError) => setServerError(e.message));
    }
  }, [id, isEdit]);

  const validate = (): boolean => {
    const e: Record<string, string> = {};
    if (!form.name.trim()) e.name = 'שם הסוס הוא שדה חובה';
    if (!Number.isFinite(form.age) || form.age < 1 || form.age > 40) e.age = 'גיל בין 1 ל-40';
    setErrors(e);
    return Object.keys(e).length === 0;
  };

  const onSubmit = async (ev: React.FormEvent) => {
    ev.preventDefault();
    setServerError(null);
    if (!validate()) return;
    setSaving(true);
    try {
      if (isEdit) await api.horses.update(Number(id), form);
      else await api.horses.create(form);
      navigate('/horses');
    } catch (e) {
      setServerError((e as ApiError).message);
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="card">
      <h2>{isEdit ? 'עריכת סוס' : 'סוס חדש'}</h2>
      {serverError && <div className="alert error">{serverError}</div>}
      <form onSubmit={onSubmit} noValidate>
        <div className="form-grid">
          <div className="field">
            <label>שם *</label>
            <input value={form.name} onChange={e => setForm({ ...form, name: e.target.value })} />
            {errors.name && <div className="error">{errors.name}</div>}
          </div>
          <div className="field">
            <label>גיל *</label>
            <input type="number" value={form.age}
                   onChange={e => setForm({ ...form, age: Number(e.target.value) })} />
            {errors.age && <div className="error">{errors.age}</div>}
          </div>
          <div className="field">
            <label>רמה</label>
            <select value={form.level} onChange={e => setForm({ ...form, level: e.target.value as RidingLevel })}>
              {Object.entries(LEVEL_LABELS).map(([k, v]) => <option key={k} value={k}>{v}</option>)}
            </select>
          </div>
          <div className="field">
            <label>סטטוס</label>
            <select value={form.status} onChange={e => setForm({ ...form, status: e.target.value as HorseStatus })}>
              {Object.entries(HORSE_STATUS_LABELS).map(([k, v]) => <option key={k} value={k}>{v}</option>)}
            </select>
          </div>
        </div>
        <div className="toolbar" style={{ marginTop: 16 }}>
          <button type="submit" className="primary" disabled={saving}>{saving ? 'שומר...' : 'שמירה'}</button>
          <button type="button" onClick={() => navigate('/horses')}>ביטול</button>
        </div>
      </form>
    </div>
  );
}
