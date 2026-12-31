using HorseSchool.Data;
using HorseSchool.Domain.Entities;
using HorseSchool.Domain.Enums;
using HorseSchool.Services.DTOs;
using HorseSchool.Services.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HorseSchool.Services.Services;

public class EnrollmentService
{
    private readonly HorseSchoolDbContext _db;
    public EnrollmentService(HorseSchoolDbContext db) => _db = db;

    /// <summary>
    /// כלל עסקי מרכזי: לא ניתן לרשום תלמיד לשיעור מלא,
    /// ולא ניתן לרשום אותו תלמיד פעמיים לאותו שיעור.
    /// </summary>
    public async Task<EnrollmentResponse> CreateAsync(EnrollmentRequest req)
    {
        if (!await _db.Students.AnyAsync(s => s.Id == req.StudentId))
            throw new ValidationException($"תלמיד {req.StudentId} לא קיים");

        var lesson = await _db.Lessons
            .Include(l => l.Enrollments)
            .FirstOrDefaultAsync(l => l.Id == req.LessonId)
            ?? throw new NotFoundException($"שיעור {req.LessonId} לא נמצא");

        var existing = lesson.Enrollments.FirstOrDefault(e => e.StudentId == req.StudentId);
        if (existing != null && existing.Status != EnrollmentStatus.Cancelled)
            throw new BusinessRuleException("התלמיד כבר רשום לשיעור זה");

        var activeCount = lesson.Enrollments.Count(e => e.Status != EnrollmentStatus.Cancelled);
        if (activeCount >= lesson.MaxCapacity)
            throw new BusinessRuleException("השיעור מלא — לא ניתן לרשום תלמיד נוסף");

        Enrollment entity;
        if (existing != null)
        {
            // רישום מחדש לאחר ביטול
            existing.Status = EnrollmentStatus.Registered;
            existing.EnrolledAt = DateTime.UtcNow;
            entity = existing;
        }
        else
        {
            entity = new Enrollment
            {
                StudentId = req.StudentId,
                LessonId = req.LessonId,
                Status = EnrollmentStatus.Registered,
                EnrolledAt = DateTime.UtcNow
            };
            _db.Enrollments.Add(entity);
        }

        await _db.SaveChangesAsync();
        return await GetByIdAsync(entity.Id);
    }

    public async Task<EnrollmentResponse> GetByIdAsync(int id)
    {
        var e = await _db.Enrollments.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new EnrollmentResponse
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student!.FullName,
                LessonId = x.LessonId,
                LessonTitle = x.Lesson!.Title,
                LessonStartsAt = x.Lesson!.StartsAt,
                Status = x.Status,
                EnrolledAt = x.EnrolledAt
            }).FirstOrDefaultAsync();

        return e ?? throw new NotFoundException($"רישום {id} לא נמצא");
    }

    public async Task<List<EnrollmentResponse>> GetByLessonAsync(int lessonId)
    {
        if (!await _db.Lessons.AnyAsync(l => l.Id == lessonId))
            throw new NotFoundException($"שיעור {lessonId} לא נמצא");

        return await _db.Enrollments.AsNoTracking()
            .Where(x => x.LessonId == lessonId)
            .Select(x => new EnrollmentResponse
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student!.FullName,
                LessonId = x.LessonId,
                LessonTitle = x.Lesson!.Title,
                LessonStartsAt = x.Lesson!.StartsAt,
                Status = x.Status,
                EnrolledAt = x.EnrolledAt
            }).ToListAsync();
    }

    public async Task CancelAsync(int id)
    {
        var e = await _db.Enrollments.FindAsync(id)
            ?? throw new NotFoundException($"רישום {id} לא נמצא");

        if (e.Status == EnrollmentStatus.Completed)
            throw new BusinessRuleException("לא ניתן לבטל רישום שהושלם");

        e.Status = EnrollmentStatus.Cancelled;
        await _db.SaveChangesAsync();
    }

    public async Task<EnrollmentStatsResponse> GetStatsAsync()
    {
        var lessons = await _db.Lessons.AsNoTracking()
            .Select(l => new
            {
                l.MaxCapacity,
                Active = l.Enrollments.Count(e => e.Status != EnrollmentStatus.Cancelled)
            }).ToListAsync();

        var totalCapacity = lessons.Sum(l => l.MaxCapacity);
        var totalActive = lessons.Sum(l => l.Active);

        return new EnrollmentStatsResponse
        {
            TotalStudents = await _db.Students.CountAsync(),
            TotalHorses = await _db.Horses.CountAsync(),
            TotalLessons = lessons.Count,
            TotalEnrollments = await _db.Enrollments.CountAsync(),
            ActiveEnrollments = totalActive,
            FullLessons = lessons.Count(l => l.Active >= l.MaxCapacity),
            AverageFillRate = totalCapacity == 0 ? 0 : Math.Round(totalActive / (double)totalCapacity, 3)
        };
    }
}
