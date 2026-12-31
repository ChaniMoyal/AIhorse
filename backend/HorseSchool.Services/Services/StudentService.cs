using HorseSchool.Data;
using HorseSchool.Domain.Entities;
using HorseSchool.Services.DTOs;
using HorseSchool.Services.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HorseSchool.Services.Services;

public class StudentService
{
    private readonly HorseSchoolDbContext _db;
    public StudentService(HorseSchoolDbContext db) => _db = db;

    public async Task<PagedResult<StudentResponse>> GetAllAsync(StudentQuery q)
    {
        var query = _db.Students.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x => x.FullName.Contains(s) || x.Phone.Contains(s));
        }
        if (q.Level.HasValue) query = query.Where(x => x.Level == q.Level.Value);

        query = (q.SortBy.ToLowerInvariant()) switch
        {
            "level" => q.Desc ? query.OrderByDescending(x => x.Level) : query.OrderBy(x => x.Level),
            "birthdate" => q.Desc ? query.OrderByDescending(x => x.BirthDate) : query.OrderBy(x => x.BirthDate),
            _ => q.Desc ? query.OrderByDescending(x => x.FullName) : query.OrderBy(x => x.FullName)
        };

        var total = await query.CountAsync();
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var items = await query.Skip((page - 1) * size).Take(size)
            .Select(x => new StudentResponse
            {
                Id = x.Id,
                FullName = x.FullName,
                BirthDate = x.BirthDate,
                Phone = x.Phone,
                Level = x.Level,
                Notes = x.Notes,
                EnrollmentCount = x.Enrollments.Count
            }).ToListAsync();

        return new PagedResult<StudentResponse> { Items = items, TotalCount = total, Page = page, PageSize = size };
    }

    public async Task<StudentResponse> GetByIdAsync(int id)
    {
        var s = await _db.Students.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new StudentResponse
            {
                Id = x.Id, FullName = x.FullName, BirthDate = x.BirthDate, Phone = x.Phone,
                Level = x.Level, Notes = x.Notes, EnrollmentCount = x.Enrollments.Count
            }).FirstOrDefaultAsync();

        return s ?? throw new NotFoundException($"תלמיד {id} לא נמצא");
    }

    public async Task<StudentResponse> CreateAsync(StudentRequest req)
    {
        var entity = new Student
        {
            FullName = req.FullName.Trim(),
            BirthDate = req.BirthDate,
            Phone = req.Phone.Trim(),
            Level = req.Level,
            Notes = req.Notes?.Trim()
        };
        _db.Students.Add(entity);
        await _db.SaveChangesAsync();
        return await GetByIdAsync(entity.Id);
    }

    public async Task<StudentResponse> UpdateAsync(int id, StudentRequest req)
    {
        var entity = await _db.Students.FindAsync(id)
            ?? throw new NotFoundException($"תלמיד {id} לא נמצא");

        entity.FullName = req.FullName.Trim();
        entity.BirthDate = req.BirthDate;
        entity.Phone = req.Phone.Trim();
        entity.Level = req.Level;
        entity.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Students.FindAsync(id)
            ?? throw new NotFoundException($"תלמיד {id} לא נמצא");

        var hasActive = await _db.Enrollments.AnyAsync(e => e.StudentId == id && e.Status == Domain.Enums.EnrollmentStatus.Registered);
        if (hasActive)
            throw new BusinessRuleException("לא ניתן למחוק תלמיד עם רישומים פעילים");

        _db.Students.Remove(entity);
        await _db.SaveChangesAsync();
    }
}
