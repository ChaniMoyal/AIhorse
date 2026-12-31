using HorseSchool.Domain.Entities;
using HorseSchool.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HorseSchool.Data;

/// <summary>
/// נתוני דוגמה בדויים לחלוטין. אין כאן פרטים של אנשים אמיתיים.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(HorseSchoolDbContext db)
    {
        if (await db.Students.AnyAsync()) return;

        // 22 תלמידים — "שם מלא 1" .. "שם מלא 22"
        var students = Enumerable.Range(1, 22).Select(i => new Student
        {
            FullName = $"שם מלא {i}",
            BirthDate = new DateOnly(2010 + (i % 6), (i % 12) + 1, (i % 27) + 1),
            Phone = $"050-000-{i:D4}",
            Level = (RidingLevel)((i % 3) + 1),
            Notes = i % 4 == 0 ? "טקסט לדוגמה" : null
        }).ToList();

        // 8 סוסים — "פריט 1" .. "פריט 8"
        var horses = Enumerable.Range(1, 8).Select(i => new Horse
        {
            Name = $"פריט {i}",
            Age = 4 + (i % 10),
            Level = (RidingLevel)((i % 3) + 1),
            Status = i % 5 == 0 ? HorseStatus.Unavailable : HorseStatus.Available
        }).ToList();

        // 4 מדריכים — "שם מלא 2" .. "שם מלא 5"
        var instructors = Enumerable.Range(1, 4).Select(i => new Instructor
        {
            FullName = $"שם מלא {i + 1}",
            Specialty = $"התמחות {i}"
        }).ToList();

        await db.Students.AddRangeAsync(students);
        await db.Horses.AddRangeAsync(horses);
        await db.Instructors.AddRangeAsync(instructors);
        await db.SaveChangesAsync();

        // 12 שיעורים — כותרת "כותרת 1" .. "כותרת 12"
        var lessons = new List<Lesson>();
        var baseDate = new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc);
        for (int i = 1; i <= 12; i++)
        {
            lessons.Add(new Lesson
            {
                Title = $"כותרת {i}",
                StartsAt = baseDate.AddDays(i * 2),
                DurationMinutes = 45 + (i % 3) * 15,
                Type = (LessonType)((i % 4) + 1),
                MaxCapacity = 3 + (i % 4),
                InstructorId = instructors[(i - 1) % instructors.Count].Id,
                HorseId = horses[(i - 1) % horses.Count].Id
            });
        }
        await db.Lessons.AddRangeAsync(lessons);
        await db.SaveChangesAsync();

        // רישומים — כ-30 רישומים, חלקם משלימים קיבולת (כדי להדגים את הכלל העסקי)
        var enrollments = new List<Enrollment>();
        var rnd = new Random(42);
        for (int i = 0; i < lessons.Count; i++)
        {
            var lesson = lessons[i];
            var count = Math.Min(lesson.MaxCapacity, 2 + (i % 3));
            var chosen = students.OrderBy(_ => rnd.Next()).Take(count).ToList();
            foreach (var s in chosen)
            {
                enrollments.Add(new Enrollment
                {
                    StudentId = s.Id,
                    LessonId = lesson.Id,
                    Status = EnrollmentStatus.Registered,
                    EnrolledAt = DateTime.UtcNow.AddDays(-(i + 1))
                });
            }
        }
        await db.Enrollments.AddRangeAsync(enrollments);
        await db.SaveChangesAsync();
    }
}
