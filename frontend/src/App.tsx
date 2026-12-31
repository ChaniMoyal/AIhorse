import { NavLink, Route, Routes } from 'react-router-dom';
import Dashboard from './pages/Dashboard';
import StudentsList from './pages/StudentsList';
import StudentForm from './pages/StudentForm';
import HorsesList from './pages/HorsesList';
import HorseForm from './pages/HorseForm';
import LessonsList from './pages/LessonsList';
import LessonEnrollments from './pages/LessonEnrollments';

export default function App() {
  return (
    <div className="layout">
      <aside className="sidebar">
        <h1>בית ספר לרכיבת סוסים</h1>
        <nav>
          <NavLink to="/" end>לוח בקרה</NavLink>
          <NavLink to="/students">תלמידים</NavLink>
          <NavLink to="/horses">סוסים</NavLink>
          <NavLink to="/lessons">שיעורים</NavLink>
        </nav>
      </aside>
      <main className="content">
        <Routes>
          <Route path="/" element={<Dashboard />} />
          <Route path="/students" element={<StudentsList />} />
          <Route path="/students/new" element={<StudentForm />} />
          <Route path="/students/:id/edit" element={<StudentForm />} />
          <Route path="/horses" element={<HorsesList />} />
          <Route path="/horses/new" element={<HorseForm />} />
          <Route path="/horses/:id/edit" element={<HorseForm />} />
          <Route path="/lessons" element={<LessonsList />} />
          <Route path="/lessons/:id/enrollments" element={<LessonEnrollments />} />
        </Routes>
      </main>
    </div>
  );
}
