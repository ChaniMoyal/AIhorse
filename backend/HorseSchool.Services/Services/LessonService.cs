using HorseSchool.Data;
using HorseSchool.Domain.Entities;
using HorseSchool.Domain.Enums;
using HorseSchool.Services.DTOs;
using HorseSchool.Services.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HorseSchool.Services.Services;

public class LessonService
{
    private readonly HorseSchoolDbContext _db;
    public LessonService(HorseSchoolDbContext db) => _db = db;

    public async Task<PagedResult<LessonResponse>> GetAllAsync(LessonQuery q)
    {
        var query = _db.Lessons.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x => x.Title.Contains(s));
        }
        if (q.Type.HasValue) query = query.Where(x => x.Type == q.Type.Value);
        if (q.From.HasValue) query = query.Where(x => x.StartsAt >= q.From.Value);
        if (q.To.HasValue) query = query.Where(x => x.StartsAt <= q.To.Value);

        query = (q.SortBy.ToLowerInvariant()) switch
        {
            "title" => q.Desc ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),
            _ => q.Desc ? query.OrderByDescending(x => x.StartsAt) : query.OrderBy(x => x.StartsAt)
        };

        var total = await query.CountAsync();
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var items = await query.Skip((page - 1) * size).Take(size)
            .Select(x => new LessonResponse
            {
                Id = x.Id,
                Title = x.Title,
                StartsAt = x.StartsAt,
                DurationMinutes = x.DurationMinutes,
                Type = x.Type,
                MaxCapacity = x.MaxCapacity,
                InstructorId = x.InstructorId,
                InstructorName = x.Instructor!.FullName,
                HorseId = x.HorseId,
                HorseName = x.Horse!.Name,
                EnrolledCount = x.Enrollments.Count(e => e.Status != EnrollmentStatus.Cancelled),
                AvailableSpots = x.MaxCapacity - x.Enrollments.Count(e => e.Status != EnrollmentStatus.Cancelled)
            }).ToListAsync();

        return new PagedResult<LessonResponse> { Items = items, TotalCount = total, Page = page, PageSize = size };
    }

    public async Task<LessonResponse> GetByIdAsync(int id)
    {
        var l = await _db.Lessons.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new LessonResponse
            {
                Id = x.Id, Title = x.Title, StartsAt = x.StartsAt, DurationMinutes = x.DurationMinutes,
                Type = x.Type, MaxCapacity = x.MaxCapacity,
                InstructorId = x.InstructorId, InstructorName = x.Instructor!.FullName,
                HorseId = x.HorseId, HorseName = x.Horse!.Name,
                EnrolledCount = x.Enrollments.Count(e => e.Status != EnrollmentStatus.Cancelled),
                AvailableSpots = x.MaxCapacity - x.Enrollments.Count(e => e.Status != EnrollmentStatus.Cancelled)
            }).FirstOrDefaultAsync();

        return l ?? throw new NotFoundException($"שיעור {id} לא נמצא");
    }

    public async Task<LessonResponse> CreateAsync(LessonRequest req)
    {
        await ValidateRefsAsync(req);

        var entity = new Lesson
        {
            Title = req.Title.Trim(),
            StartsAt = req.StartsAt,
            DurationMinutes = req.DurationMinutes,
            Type = req.Type,
            MaxCapacity = req.MaxCapacity,
            InstructorId = req.InstructorId,
            HorseId = req.HorseId
        };
        _db.Lessons.Add(entity);
        await _db.SaveChangesAsync();
        return await GetByIdAsync(entity.Id);
    }

    public async Task<LessonResponse> UpdateAsync(int id, LessonRequest req)
    {
        var entity = await _db.Lessons.FindAsync(id)
            ?? throw new NotFoundException($"שיעור {id} לא נמצא");

        await ValidateRefsAsync(req);

        var activeCount = await _db.Enrollments.CountAsync(e => e.LessonId == id && e.Status != EnrollmentStatus.Cancelled);
        if (req.MaxCapacity < activeCount)
            throw new BusinessRuleException($"לא ניתן להקטין קיבולת מתחת למספר הרשומים ({activeCount})");

        entity.Title = req.Title.Trim();
        entity.StartsAt = req.StartsAt;
        entity.DurationMinutes = req.DurationMinutes;
        entity.Type = req.Type;
        entity.MaxCapacity = req.MaxCapacity;
        entity.InstructorId = req.InstructorId;
        entity.HorseId = req.HorseId;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Lessons.FindAsync(id)
            ?? throw new NotFoundException($"שיעור {id} לא נמצא");

        var hasActive = await _db.Enrollments.AnyAsync(e => e.LessonId == id && e.Status == EnrollmentStatus.Registered);
        if (hasActive)
            throw new BusinessRuleException("לא ניתן למחוק שיעור עם רישומים פעילים");

        _db.Lessons.Remove(entity);
        await _db.SaveChangesAsync();
    }

    private async Task ValidateRefsAsync(LessonRequest req)
    {
        if (!await _db.Instructors.AnyAsync(i => i.Id == req.InstructorId))
            throw new ValidationException($"מדריך {req.InstructorId} לא קיים");
        if (!await _db.Horses.AnyAsync(h => h.Id == req.HorseId))
            throw new ValidationException($"סוס {req.HorseId} לא קיים");
    }
}
