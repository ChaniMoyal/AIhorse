# בית ספר לרכיבת סוסים — מערכת רישום (Full-Stack)

מערכת לניהול רישום תלמידים לשיעורי רכיבה, שיבוץ סוסים ומדריכים, ומעקב תפוסת שיעורים.

> **הערה:** כל שמות האנשים, הסוסים, הכותרות וההערות במערכת הם **נתוני דוגמה בדויים** (`שם מלא 1`, `פריט 1`, `כותרת 1`, `טקסט לדוגמה`). אין להכניס למערכת פרטים של אנשים אמיתיים.

## סטאק וגרסאות

| רכיב | טכנולוגיה | גרסה |
|---|---|---|
| Frontend | TypeScript + React + Vite | TS 5.6, React 18.3, Vite 5.4 |
| Backend | C# / ASP.NET Core Web API | .NET 9.0 |
| DB | SQLite + EF Core | EF Core 9.0.0 |
| API Docs | Swagger / Swashbuckle | 6.9.0 |
| MCP Server | ModelContextProtocol (MCP C# SDK) | 2.4.1 (תואם net9.0) |
| Tests | xUnit | — |

> **הערה על גרסת .NET:** הדרישה המקורית הייתה .NET 8, אך חבילת ה-MCP העדכנית (2.5.0) דורשת .NET 10. לכן הפרויקט בנוי על **.NET 9** עם **MCP 2.4.1**, שתומך ב-net9.0 (וגם ב-net8.0). אם תרצה .NET 8 — שנה את `TargetFramework` בכל ה-`.csproj` ל-`net8.0`; הקוד תואם.

## מבנה הפרויקט

```
HorseRidingSchool/
├── backend/
│   ├── HorseSchool.sln
│   ├── HorseSchool.Domain/        # ישויות + Enums
│   │   ├── Entities/  (Student, Horse, Instructor, Lesson, Enrollment)
│   │   └── Enums/     (RidingLevel, HorseStatus, LessonType, EnrollmentStatus)
│   ├── HorseSchool.Data/          # DbContext + Seed
│   │   ├── HorseSchoolDbContext.cs
│   │   └── DataSeeder.cs          # 22 תלמידים, 8 סוסים, 4 מדריכים, 12 שיעורים, ~35 רישומים
│   ├── HorseSchool.Services/      # לוגיקה עסקית + DTOs + חריגות
│   │   ├── DTOs/
│   │   ├── Exceptions/
│   │   └── Services/  (StudentService, HorseService, LessonService, EnrollmentService)
│   ├── HorseSchool.Api/           # Web API
│   │   ├── Controllers/  (Students, Horses, Lessons, Enrollments)
│   │   ├── Middleware/   (ExceptionMiddleware → ProblemDetails)
│   │   └── Program.cs
│   ├── HorseSchool.McpServer/     # MCP Server (stdio)
│   │   ├── Program.cs
│   │   └── Tools/SchoolTools.cs   # 4 כלים
│   └── HorseSchool.Tests/         # xUnit — בדיקות כלל עסקי
│       └── EnrollmentRulesTests.cs
└── frontend/
    ├── package.json / vite.config.ts / tsconfig.json / index.html
    └── src/
        ├── types/index.ts
        ├── services/api.ts
        ├── pages/  (Dashboard, StudentsList, StudentForm, HorsesList, HorseForm, LessonsList, LessonEnrollments)
        ├── App.tsx / main.tsx / styles.css
```

## מודל נתונים

```mermaid
erDiagram
    STUDENT ||--o{ ENROLLMENT : "נרשם"
    LESSON  ||--o{ ENROLLMENT : "מכיל"
    INSTRUCTOR ||--o{ LESSON : "מלמד"
    HORSE ||--o{ LESSON : "משויך"

    STUDENT {
        int Id PK
        string FullName "required, max 100"
        date BirthDate
        string Phone "required, max 20"
        int Level "enum RidingLevel"
        string Notes "nullable, max 500"
    }
    HORSE {
        int Id PK
        string Name "required, unique, max 100"
        int Age
        int Level "enum RidingLevel"
        int Status "enum HorseStatus"
    }
    INSTRUCTOR {
        int Id PK
        string FullName "required, max 100"
        string Specialty "max 100"
    }
    LESSON {
        int Id PK
        string Title "required, max 150"
        datetime StartsAt "indexed"
        int DurationMinutes
        int Type "enum LessonType"
        int MaxCapacity
        int InstructorId FK
        int HorseId FK
    }
    ENROLLMENT {
        int Id PK
        int StudentId FK
        int LessonId FK
        int Status "enum EnrollmentStatus"
        datetime EnrolledAt
    }
```

- **קשר רבים-לרבים:** `Student` ↔ `Lesson` דרך `Enrollment`.
- **אילוץ ייחודיות:** `(StudentId, LessonId)` — מונע רישום כפול.
- **מחיקה מוגבלת:** `Lesson.InstructorId` / `Lesson.HorseId` — `Restrict` (לא מוחקים סוס/מדריך שמשויך לשיעור).
- **אינדקסים:** `Student.FullName`, `Horse.Name` (unique), `Lesson.StartsAt`.

## API — Endpoints

| Method | Route | Body | Response | קודים |
|---|---|---|---|---|
| GET | `/api/students?search=&level=&page=1&pageSize=10&sortBy=&desc=` | — | `PagedResult<StudentResponse>` | 200 |
| GET | `/api/students/{id}` | — | `StudentResponse` | 200, 404 |
| POST | `/api/students` | `StudentRequest` | `StudentResponse` | 201, 400 |
| PUT | `/api/students/{id}` | `StudentRequest` | `StudentResponse` | 200, 400, 404 |
| DELETE | `/api/students/{id}` | — | — | 204, 404, 409 |
| GET | `/api/horses?search=&status=&level=&page=&pageSize=&sortBy=&desc=` | — | `PagedResult<HorseResponse>` | 200 |
| GET | `/api/horses/{id}` | — | `HorseResponse` | 200, 404 |
| POST | `/api/horses` | `HorseRequest` | `HorseResponse` | 201, 400, 409 |
| PUT | `/api/horses/{id}` | `HorseRequest` | `HorseResponse` | 200, 400, 404, 409 |
| DELETE | `/api/horses/{id}` | — | — | 204, 404, 409 |
| GET | `/api/lessons?search=&type=&from=&to=&page=&pageSize=&sortBy=&desc=` | — | `PagedResult<LessonResponse>` | 200 |
| GET | `/api/lessons/{id}` | — | `LessonResponse` | 200, 404 |
| POST | `/api/lessons` | `LessonRequest` | `LessonResponse` | 201, 400 |
| PUT | `/api/lessons/{id}` | `LessonRequest` | `LessonResponse` | 200, 400, 404, 409 |
| DELETE | `/api/lessons/{id}` | — | — | 204, 404, 409 |
| POST | `/api/enrollments` | `EnrollmentRequest` | `EnrollmentResponse` | 201, 400, 404, **409** |
| GET | `/api/enrollments/{id}` | — | `EnrollmentResponse` | 200, 404 |
| GET | `/api/enrollments/by-lesson/{lessonId}` | — | `EnrollmentResponse[]` | 200, 404 |
| POST | `/api/enrollments/{id}/cancel` | — | — | 204, 404, 409 |
| GET | `/api/enrollments/stats` | — | `EnrollmentStatsResponse` | 200 |

### דוגמאות JSON

**POST /api/students**
```json
{
  "fullName": "שם מלא 23",
  "birthDate": "2012-05-01",
  "phone": "050-1234567",
  "level": "Beginner",
  "notes": "טקסט לדוגמה"
}
```
תשובה 201:
```json
{
  "id": 23,
  "fullName": "שם מלא 23",
  "birthDate": "2012-05-01",
  "phone": "050-1234567",
  "level": "Beginner",
  "notes": "טקסט לדוגמה",
  "enrollmentCount": 0
}
```

**POST /api/enrollments** — הפרת כלל עסקי (409):
```json
{
  "title": "הפרת כלל עסקי",
  "status": 409,
  "detail": "השיעור מלא — לא ניתן לרשום תלמיד נוסף",
  "instance": "/api/enrollments"
}
```

**שגיאת ולידציה (400)** — ProblemDetails סטנדרטי של ASP.NET Core עם `errors`.

## כללים עסקיים (נאכפים בשרת)

| מצב | מותר/אסור | הודעה | קוד HTTP |
|---|---|---|---|
| רישום תלמיד לשיעור מלא (תפוסה ≥ קיבולת) | אסור | "השיעור מלא — לא ניתן לרשום תלמיד נוסף" | 409 |
| רישום אותו תלמיד לאותו שיעור פעמיים | אסור | "התלמיד כבר רשום לשיעור זה" | 409 |
| רישום מחדש לאחר ביטול | מותר | — | 201 |
| מחיקת תלמיד עם רישומים פעילים | אסור | "לא ניתן למחוק תלמיד עם רישומים פעילים" | 409 |
| מחיקת סוס שמשויך לשיעור | אסור | "לא ניתן למחוק סוס שמשויך לשיעור" | 409 |
| מחיקת שיעור עם רישומים פעילים | אסור | "לא ניתן למחוק שיעור עם רישומים פעילים" | 409 |
| הקטנת קיבולת מתחת למספר הרשומים | אסור | "לא ניתן להקנות קיבולת מתחת למספר הרשומים" | 409 |
| שם סוס כפול | אסור | "כבר קיים סוס בשם '...'" | 409 |
| ביטול רישום שהושלם | אסור | "לא ניתן לבטל רישום שהושלם" | 409 |

## מסכים (Frontend)

| מסך | מה מוצג | פעולות |
|---|---|---|
| **לוח בקרה** (`/`) | 6 כרטיסי סטטיסטיקה: תלמידים, סוסים, שיעורים, רישומים פעילים, שיעורים מלאים, אחוז תפוסה | — |
| **תלמידים** (`/students`) | טבלה: שם, טלפון, רמה, תאריך לידה, רישומים | חיפוש, סינון לפי רמה, מיון, עמודים, הוספה, עריכה, מחיקה |
| **טופס תלמיד** (`/students/new`, `/students/:id/edit`) | שדות: שם, טלפון, תאריך לידה, רמה, הערות | ולידציה בצד לקוח + שגיאות מהשרת, שמירה, ביטול |
| **סוסים** (`/horses`) | טבלה: שם, גיל, רמה, סטטוס, שיעורים | חיפוש, סינון לפי סטטוס/רמה, עמודים, הוספה, עריכה, מחיקה |
| **טופס סוס** (`/horses/new`, `/horses/:id/edit`) | שדות: שם, גיל, רמה, סטטוס | ולידציה, שמירה, ביטול |
| **שיעורים** (`/lessons`) | טבלה: כותרת, תאריך, סוג, מדריך, סוס, תפוסה | חיפוש, סינון לפי סוג/טווח תאריכים, עמודים, מעבר לרישומים |
| **רישומים לשיעור** (`/lessons/:id/enrollments`) | תפוסה + טבלת רישומים | רישום תלמיד (מציג 409 אם מלא/כפול), ביטול רישום |

מצבי טעינה/שגיאה/ריק מטופלים בכל המסכים.

## הרצה

### דרישות מוקדמות
- .NET SDK 9.0
- Node.js 20+ ו-npm

### 1. Backend (Web API)
```bash
cd backend/HorseSchool.Api
dotnet run --urls http://localhost:5080
```
- ה-DB (`horseschool.db`) נוצר אוטומטית עם נתוני דוגמה בהרצה הראשונה.
- Swagger: http://localhost:5080/swagger

### 2. Frontend
```bash
cd frontend
npm install
npm run dev
```
- http://localhost:5173 (Vite מפנה `/api` ל-`http://localhost:5080`).

### 3. MCP Server
```bash
cd backend/HorseSchool.McpServer
dotnet run
```
- רץ ב-**stdio** (JSON-RPC על stdin/stdout) — מתחבר ל-`horseschool.db` של ה-API.
- ניתן להגדיר מיקום DB אחר: `HORSESCHOOL_DB=/path/to/horseschool.db dotnet run`.
- הכלים: `search_students(query, limit)`, `get_lesson_availability(lessonId)`, `get_enrollment_stats()`, `get_upcoming_lessons(limit)`.
- דוגמת קונפיגורציה ל-MCP client (Claude Desktop / VS Code):
```json
{
  "mcpServers": {
    "horse-school": {
      "command": "dotnet",
      "args": ["run", "--project", "C:/Users/huser/HorseRidingSchool/backend/HorseSchool.McpServer"]
    }
  }
}
```

### 4. בדיקות
```bash
cd backend
dotnet test
```

## אבטחה
- אין סיסמאות/מחרוזות חיבור בקוד — `appsettings.json` + משתני סביבה (`HORSESCHOOL_DB`).
- ולידציה בצד השרת (DataAnnotations) + בצד הלקוח.
- CORS מוגבל ל-`http://localhost:5173` ו-`http://localhost:3000`.
- Rate limiting: 120 בקשות לדקה לכל IP.
- טיפול שגיאות גלובלי → `ProblemDetails`.
- **אין אימות (Authentication)** — המערכת מיועדת לשימוש פנימי/הדגמה.

## שלבי בנייה — סטטוס
1. ✅ מודל נתונים + Seed (22 תלמידים, 8 סוסים, 4 מדריכים, 12 שיעורים, ~35 רישומים)
2. ✅ Web API CRUD + ולידציה + Swagger
3. ✅ כלל עסקי + 3 בדיקות יחידה (`dotnet test` — עוברות)
4. ✅ Frontend (7 מסכים, RTL, חיפוש/סינון/עימוד, ולידציה)
5. ✅ MCP Server (4 כלים, stdio) — נבדק בפועל
6. ✅ README
