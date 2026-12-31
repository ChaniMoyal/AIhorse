import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { api, ApiError } from '../services/api';
import { LEVEL_LABELS, type RidingLevel, type StudentRequest } from '../types';

const PHONE_RE = /^0\d{1,2}-?\d{3}-?\d{4}$/;

export default function StudentForm() {
  const { id } = useParams();
  const isEdit = !!id;
  const navigate = useNavigate();

  const [form, setForm] = useState<StudentRequest>({
    fullName: '', birthDate: '', phone: '', level: 'Beginner', notes: '',
  });
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [serverError, setServerError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (isEdit) {
      api.students.get(Number(id))
        .then(s => setForm({
          fullName: s.fullName, birthDate: s.birthDate, phone: s.phone,
          level: s.level, notes: s.notes ?? '',
        }))
        .catch((e: ApiError) => setServerError(e.message));
    }
  }, [id, isEdit]);

  const validate = (): boolean => {
    const e: Record<string, string> = {};
    if (!form.fullName.trim()) e.fullName = 'שם מלא הוא שדה חובה';
    else if (form.fullName.trim().length < 2) e.fullName = 'שם חייב להיות באורך 2 תווים לפחות';
    if (!form.birthDate) e.birthDate = 'תאריך לידה הוא שדה חובה';
    if (!form.phone.trim()) e.phone = 'טלפון הוא שדה חובה';
    else if (!PHONE_RE.test(form.phone.trim())) e.phone = 'פורמט טלפון לא תקין (לדוגמה: 050-1234567)';
    setErrors(e);
    return Object.keys(e).length === 0;
  };

  const onSubmit = async (ev: React.FormEvent) => {
    ev.preventDefault();
    setServerError(null);
    if (!validate()) return;
    setSaving(true);
    try {
      if (isEdit) await api.students.update(Number(id), form);
      else await api.students.create(form);
      navigate('/students');
    } catch (e) {
      setServerError((e as ApiError).message);
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="card">
      <h2>{isEdit ? 'עריכת תלמיד' : 'תלמיד חדש'}</h2>
      {serverError && <div className="alert error">{serverError}</div>}
      <form onSubmit={onSubmit} noValidate>
        <div className="form-grid">
          <div className="field">
            <label>שם מלא *</label>
            <input value={form.fullName} onChange={e => setForm({ ...form, fullName: e.target.value })} />
            {errors.fullName && <div className="error">{errors.fullName}</div>}
          </div>
          <div className="field">
            <label>טלפון *</label>
            <input value={form.phone} placeholder="050-1234567"
                   onChange={e => setForm({ ...form, phone: e.target.value })} />
            {errors.phone && <div className="error">{errors.phone}</div>}
          </div>
          <div className="field">
            <label>תאריך לידה *</label>
            <input type="date" value={form.birthDate}
                   onChange={e => setForm({ ...form, birthDate: e.target.value })} />
            {errors.birthDate && <div className="error">{errors.birthDate}</div>}
          </div>
          <div className="field">
            <label>רמה</label>
            <select value={form.level} onChange={e => setForm({ ...form, level: e.target.value as RidingLevel })}>
              {Object.entries(LEVEL_LABELS).map(([k, v]) => <option key={k} value={k}>{v}</option>)}
            </select>
          </div>
          <div className="field full">
            <label>הערות</label>
            <textarea rows={3} value={form.notes ?? ''}
                      onChange={e => setForm({ ...form, notes: e.target.value })} />
          </div>
        </div>
        <div className="toolbar" style={{ marginTop: 16 }}>
          <button type="submit" className="primary" disabled={saving}>{saving ? 'שומר...' : 'שמירה'}</button>
          <button type="button" onClick={() => navigate('/students')}>ביטול</button>
        </div>
      </form>
    </div>
  );
}
