using HorseSchool.Data;
using HorseSchool.Domain.Entities;
using HorseSchool.Domain.Enums;
using HorseSchool.Services.DTOs;
using HorseSchool.Services.Exceptions;
using HorseSchool.Services.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HorseSchool.Tests;

/// <summary>בדיקות לכללים העסקיים של הרישום (נאכפים בשרת).</summary>
public class EnrollmentRulesTests : IDisposable
{
    private readonly SqliteConnection _conn;
    private readonly HorseSchoolDbContext _db;
    private readonly EnrollmentService _service;

    public EnrollmentRulesTests()
    {
        _conn = new SqliteConnection("DataSource=:memory:");
        _conn.Open();
        var opts = new DbContextOptionsBuilder<HorseSchoolDbContext>().UseSqlite(_conn).Options;
        _db = new HorseSchoolDbContext(opts);
        _db.Database.EnsureCreated();
        _service = new EnrollmentService(_db);
    }

    private async Task<(Student, Lesson)> SeedLessonAsync(int capacity = 2)
    {
        var instructor = new Instructor { FullName = "שם מלא 2", Specialty = "התמחות 1" };
        var horse = new Horse { Name = "פריט 1", Age = 6, Level = RidingLevel.Beginner, Status = HorseStatus.Available };
        var lesson = new Lesson
        {
            Title = "כותרת 1", StartsAt = DateTime.UtcNow.AddDays(1), DurationMinutes = 60,
            Type = LessonType.Group, MaxCapacity = capacity, Instructor = instructor, Horse = horse
        };
        var student = new Student { FullName = "שם מלא 1", BirthDate = new DateOnly(2012, 1, 1), Phone = "050-1234567" };
        _db.AddRange(lesson, student);
        await _db.SaveChangesAsync();
        return (student, lesson);
    }

    [Fact]
    public async Task Register_WhenLessonIsFull_ThrowsBusinessRule()
    {
        var (s1, lesson) = await SeedLessonAsync(capacity: 1);
        var s2 = new Student { FullName = "שם מלא 3", BirthDate = new DateOnly(2012, 1, 1), Phone = "050-1234568" };
        _db.Students.Add(s2);
        await _db.SaveChangesAsync();

        await _service.CreateAsync(new EnrollmentRequest { StudentId = s1.Id, LessonId = lesson.Id });

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _service.CreateAsync(new EnrollmentRequest { StudentId = s2.Id, LessonId = lesson.Id }));
        Assert.Contains("מלא", ex.Message);
    }

    [Fact]
    public async Task Register_SameStudentTwice_ThrowsBusinessRule()
    {
        var (s1, lesson) = await SeedLessonAsync(capacity: 5);
        await _service.CreateAsync(new EnrollmentRequest { StudentId = s1.Id, LessonId = lesson.Id });

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _service.CreateAsync(new EnrollmentRequest { StudentId = s1.Id, LessonId = lesson.Id }));
        Assert.Contains("כבר רשום", ex.Message);
    }

    [Fact]
    public async Task Register_AfterCancel_IsAllowed()
    {
        var (s1, lesson) = await SeedLessonAsync(capacity: 1);
        var created = await _service.CreateAsync(new EnrollmentRequest { StudentId = s1.Id, LessonId = lesson.Id });
        await _service.CancelAsync(created.Id);

        var again = await _service.CreateAsync(new EnrollmentRequest { StudentId = s1.Id, LessonId = lesson.Id });
        Assert.Equal(EnrollmentStatus.Registered, again.Status);
    }

    public void Dispose()
    {
        _db.Dispose();
        _conn.Dispose();
    }
}
