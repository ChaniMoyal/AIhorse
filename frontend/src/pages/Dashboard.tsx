import { useEffect, useState } from 'react';
import { api, ApiError } from '../services/api';
import type { EnrollmentStats } from '../types';

export default function Dashboard() {
  const [stats, setStats] = useState<EnrollmentStats | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    api.enrollments.stats()
      .then(setStats)
      .catch((e: ApiError) => setError(e.message));
  }, []);

  if (error) return <div className="alert error">{error}</div>;
  if (!stats) return <div className="card">טוען...</div>;

  const cards = [
    { label: 'תלמידים', value: stats.totalStudents },
    { label: 'סוסים', value: stats.totalHorses },
    { label: 'שיעורים', value: stats.totalLessons },
    { label: 'רישומים פעילים', value: stats.activeEnrollments },
    { label: 'שיעורים מלאים', value: stats.fullLessons },
    { label: 'אחוז תפוסה ממוצע', value: `${Math.round(stats.averageFillRate * 100)}%` },
  ];

  return (
    <>
      <h2>לוח בקרה</h2>
      <div className="stats-grid">
        {cards.map(c => (
          <div className="stat" key={c.label}>
            <div className="value">{c.value}</div>
            <div className="label">{c.label}</div>
          </div>
        ))}
      </div>
    </>
  );
}
