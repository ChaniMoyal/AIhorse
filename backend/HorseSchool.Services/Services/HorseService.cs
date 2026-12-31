using HorseSchool.Data;
using HorseSchool.Domain.Entities;
using HorseSchool.Services.DTOs;
using HorseSchool.Services.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HorseSchool.Services.Services;

public class HorseService
{
    private readonly HorseSchoolDbContext _db;
    public HorseService(HorseSchoolDbContext db) => _db = db;

    public async Task<PagedResult<HorseResponse>> GetAllAsync(HorseQuery q)
    {
        var query = _db.Horses.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x => x.Name.Contains(s));
        }
        if (q.Status.HasValue) query = query.Where(x => x.Status == q.Status.Value);
        if (q.Level.HasValue) query = query.Where(x => x.Level == q.Level.Value);

        query = (q.SortBy.ToLowerInvariant()) switch
        {
            "age" => q.Desc ? query.OrderByDescending(x => x.Age) : query.OrderBy(x => x.Age),
            "status" => q.Desc ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
            _ => q.Desc ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name)
        };

        var total = await query.CountAsync();
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var items = await query.Skip((page - 1) * size).Take(size)
            .Select(x => new HorseResponse
            {
                Id = x.Id, Name = x.Name, Age = x.Age, Level = x.Level, Status = x.Status,
                LessonCount = x.Lessons.Count
            }).ToListAsync();

        return new PagedResult<HorseResponse> { Items = items, TotalCount = total, Page = page, PageSize = size };
    }

    public async Task<HorseResponse> GetByIdAsync(int id)
    {
        var h = await _db.Horses.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new HorseResponse
            {
                Id = x.Id, Name = x.Name, Age = x.Age, Level = x.Level, Status = x.Status,
                LessonCount = x.Lessons.Count
            }).FirstOrDefaultAsync();

        return h ?? throw new NotFoundException($"סוס {id} לא נמצא");
    }

    public async Task<HorseResponse> CreateAsync(HorseRequest req)
    {
        if (await _db.Horses.AnyAsync(x => x.Name == req.Name.Trim()))
            throw new BusinessRuleException($"כבר קיים סוס בשם '{req.Name.Trim()}'");

        var entity = new Horse
        {
            Name = req.Name.Trim(),
            Age = req.Age,
            Level = req.Level,
            Status = req.Status
        };
        _db.Horses.Add(entity);
        await _db.SaveChangesAsync();
        return await GetByIdAsync(entity.Id);
    }

    public async Task<HorseResponse> UpdateAsync(int id, HorseRequest req)
    {
        var entity = await _db.Horses.FindAsync(id)
            ?? throw new NotFoundException($"סוס {id} לא נמצא");

        if (await _db.Horses.AnyAsync(x => x.Id != id && x.Name == req.Name.Trim()))
            throw new BusinessRuleException($"כבר קיים סוס בשם '{req.Name.Trim()}'");

        entity.Name = req.Name.Trim();
        entity.Age = req.Age;
        entity.Level = req.Level;
        entity.Status = req.Status;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Horses.FindAsync(id)
            ?? throw new NotFoundException($"סוס {id} לא נמצא");

        var hasLessons = await _db.Lessons.AnyAsync(l => l.HorseId == id);
        if (hasLessons)
            throw new BusinessRuleException("לא ניתן למחוק סוס שמשויך לשיעור");

        _db.Horses.Remove(entity);
        await _db.SaveChangesAsync();
    }
}
